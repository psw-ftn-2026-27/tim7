# Rezultati namernih grešaka

Bez grešaka prolazi svih 372 testa modula Exploration. Od 28 grešaka testovi su uhvatili 12.

| Greška | Šta je pokvareno | Uhvaćena |
|---|---|---|
| `maker-completed` | Razglednica se pravi i od nekompletirane tačke | da (jedinični) |
| `maker-tourist` | Ne proverava se da je obilazak tog turiste | **ne** |
| `maker-tour` | Ne proverava se da je obilazak te ture | **ne** |
| `maker-photo-ignored` | Domen zanemaruje fotografiju turiste | **ne** |
| `maker-selection-ignored` | Zanemaruje se izabrani odlomak | **ne** |
| `maker-message-lost` | Poruka se gubi | **ne** |
| `excerpt-contains` | Odlomak ne mora biti deo priče | da (jedinični) |
| `excerpt-ignorecase` | Odlomak se poredi bez razlike velikih i malih slova | **ne** |
| `excerpt-boundary` | Odlomak od tačno 300 znakova se odbija | da (jedinični) |
| `excerpt-emoji` | Početak priče može da preseče emoji | da (jedinični) |
| `message-boundary` | Poruka od tačno 200 znakova se odbija | da (jedinični) |
| `open-overwrite` | Kasnije otvaranje menja vreme prvog | da (jedinični) |
| `open-own` | Računa se i autorovo otvaranje | da (jedinični) |
| `period-start-excl` | Prvi dan ne pripada periodu | da (jedinični) |
| `period-end-excl` | Poslednji dan ne pripada periodu | da (jedinični) |
| `weeks-sunday-start` | Period koji počinje nedeljom dobija prvu nedelju od osam dana | **ne** |
| `weeks-8-days` | Pune nedelje posle prve traju osam dana | **ne** |
| `weeks-end-on-sunday` | Period koji se završava nedeljom izaziva grešku | **ne** |
| `top-group-by-name` | Tačke sa istim imenom se spajaju | **ne** |
| `top-tie` | Redosled pri istom broju razglednica nije određen | **ne** |
| `start-own-postcard` | Obilazak pamti i sopstvenu razglednicu | da (jedinični) |
| `mine-order` | Tabla prikazuje najstarije prvo | **ne** |
| `mine-everyones` | Tabla prikazuje razglednice svih turista | da (integracioni) |
| `cleanup-forgets-postcards` | Čišćenje ne zna za slike razglednica | **ne** |
| `draft-without-completion` | Nacrt se dobija i za nekompletiranu tačku | **ne** |
| `service-photo-dropped` | Servis ne čuva fotografiju | **ne** |
| `stats-foreign-author` | Statistiku vidi i drugi autor | da (integracioni) |
| `api-photo-dropped` | Kontroler ne čita fotografiju | **ne** |

Svaka greška je prvo pokrenuta zasebno nad jediničnim testovima razglednica i obilazaka. Šesnaest neuhvaćenih je zatim uključeno zajedno i pokrenuto nad svim testovima modula: svih 372 je prošlo.

Greške `weeks-sunday-start` i `weeks-end-on-sunday` bi stari test uhvatio samo kada se pokrene nedeljom. To je utvrđeno računanjem za svih sedam dana, a ne pokretanjem testova nedeljom.

Posle dodavanja dva testa iz `testovi-podele-na-nedelje.patch` uhvaćene su i sve tri `weeks-*` greške.
