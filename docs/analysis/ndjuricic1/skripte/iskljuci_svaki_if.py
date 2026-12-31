"""Puts every single-line `if` of the scratch copy's Payment.Domain behind a switch, builds once,
then runs the unit tests once per switched-off `if`. Deletes nothing."""
import os
import pathlib
import re
import subprocess
from concurrent.futures import ThreadPoolExecutor

SCRATCH = pathlib.Path(__file__).parent
BACKEND = SCRATCH / "mut" / "backend"
DOMAIN = BACKEND / "Modules/Payment/Payment.Domain"
TESTS = "Modules/Payment/Payment.Tests"

guards = []
for path in sorted(DOMAIN.rglob("*.cs")):
    if "obj" in path.parts or "bin" in path.parts or path.name == "Mut.cs":
        continue
    lines = path.read_text(encoding="utf-8-sig").split("\n")
    for index, line in enumerate(lines):
        match = re.match(r"^(\s+)if \((.*)\)(\r?)$", line)
        if not match:
            continue
        guard_id = f"G{len(guards) + 1}"
        guards.append((guard_id, path.name, match[2]))
        lines[index] = f'{match[1]}if (({match[2]}) && !global::Payment.Domain.Mut.On("{guard_id}")){match[3]}'
    path.write_text("\n".join(lines), encoding="utf-8", newline="")

build = subprocess.run(["dotnet", "build", TESTS, "-p:TreatWarningsAsErrors=false"], cwd=BACKEND, capture_output=True, text=True)
print("build", build.returncode, "guards", len(guards))
if build.returncode != 0:
    print(build.stdout[-1500:])
    raise SystemExit(1)


def run(guard_id):
    result = subprocess.run(
        ["dotnet", "test", TESTS, "--no-build", "--filter", "FullyQualifiedName~Payment.Tests.Unit"],
        cwd=BACKEND, capture_output=True, text=True, timeout=120, env={**os.environ, "MUT": guard_id})
    match = re.search(r"(Passed|Failed)!\s+- Failed:\s+(\d+), Passed:\s+(\d+)", result.stdout)
    return match.groups() if match else ("NO RESULT", result.stdout[-300:], "")


with ThreadPoolExecutor(8) as pool:
    results = list(pool.map(run, ["NONE"] + [guard[0] for guard in guards]))

print("baseline", results[0])
for guard, result in zip(guards, results[1:]):
    print("survived" if result[0] == "Passed" else "caught  " if result[0] == "Failed" else result, *guard, sep="\t")
