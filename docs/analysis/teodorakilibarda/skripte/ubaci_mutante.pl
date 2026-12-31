use strict; my $r=shift; my $m='Exploration.Domain.Mut.On';
sub ed { my($f,$old,$new,$n)=@_; $n//=1; my $p="$r/$f"; open my $h,'<:raw',$p or die "$p $!"; local $/; my $t=<$h>; close $h;
 my $crlf = $t =~ s/\r\n/\n/g; my $pos=-1; for(1..$n){$pos=index($t,$old,$pos+1); die "NOT FOUND $f: $old" if $pos<0;} substr($t,$pos,length $old)=$new;
 $t =~ s/\n/\r\n/g if $crlf; open $h,'>:raw',$p; print $h $t; close $h; }
my $D='Exploration.Domain'; my $E="$D/TourExecutions/TourExecution.cs"; my $T="$D/Tours/Tour.cs"; my $A='Exploration.Application'; my $V="$A/TourExecutionTracking/TourExecutionTrackingService.cs";
open my $h,'>',"$r/$D/Mut.cs"; print $h "namespace Exploration.Domain;\npublic static class Mut { public static bool On(string id) => System.Environment.GetEnvironmentVariable(\"MUT\") == id; }\n"; close $h;
ed("$D/TourExecutions/TourProgress.cs",'<= ReachDistanceInKilometers',"<= ($m(\"D01\") ? 0.06 : ReachDistanceInKilometers)");
ed($E,'if (HasCompleted(keyPointId))',"if (!$m(\"D03\") && HasCompleted(keyPointId))");
ed($E,'EnsureIsActive("Only an active tour can complete a key point.");',"if (!$m(\"D04\")) EnsureIsActive(\"x\");");
ed($E,'if (Status != TourExecutionStatus.Active)',"if ($m(\"D05\") ? Status == TourExecutionStatus.Abandoned : Status != TourExecutionStatus.Active)");
ed($E,'if (now - LastActivityAt > ResumeWindow)',"if ($m(\"D06\") ? now - LastActivityAt >= ResumeWindow : now - LastActivityAt > ResumeWindow)");
ed($E,'if (_periods.Count == 0)',"if (!$m(\"D07\") && _periods.Count == 0)",2);
ed($E,'period = new ExecutionPeriod(StartedAt);',"period = new ExecutionPeriod($m(\"D08\") ? DateTime.UtcNow : StartedAt);");
ed($T,'if (_transportTimes.Count == 0)',"if (!$m(\"D09\") && _transportTimes.Count == 0)");
ed($T,'Description.Length < MinimumDescriptionLengthForPublishing',"Description.Length < ($m(\"D10\") ? 50 : MinimumDescriptionLengthForPublishing)");
ed($T,'_keyPoints.Count < MinimumKeyPointsForPublishing',"_keyPoints.Count < ($m(\"D11\") ? 1 : MinimumKeyPointsForPublishing)");
ed($T,'EnsurePublishingRulesAreMet();',"if (!$m(\"D12\")) EnsurePublishingRulesAreMet();",2);
ed("$D/TourExecutions/TourExecutionStarter.cs",'postcard.TouristId != touristId',"($m(\"D13\") || postcard.TouristId != touristId)");
my $H='await _paymentApi.HasPurchasedAsync(touristId, tour.Id);';
ed($V,$H,"!$m(\"S04\") && await _paymentApi.HasPurchasedAsync(touristId, tour.Id);",3);
ed($V,$H,"$m(\"S05\") || !$m(\"S03\") && await _paymentApi.HasPurchasedAsync(touristId, tour.Id);",2);
ed($V,$H,"$m(\"S02\") || !$m(\"S01\") && await _paymentApi.HasPurchasedAsync(touristId, tour.Id);",1);
my $R="Exploration.Infrastructure/Persistence/TourExecutions/TourExecutionRepository.cs";
ed($R,'        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .OrderByDescending',"        if ($m(\"S06\")) return _dbContext.TourExecutions.Where(execution => execution.TouristId == touristId && execution.TourId == tourId).OrderBy(execution => execution.StartedAt).FirstAsync();
        return _dbContext.TourExecutions
            .Where(execution => execution.TouristId == touristId && execution.TourId == tourId)
            .OrderByDescending");
my $U="$A/TourAuthoring/TourAuthoringService.cs";
ed($U,'chat?.Unlock();',"if (!$m(\"S07\")) chat?.Unlock();");
ed($U,'_tourNarrator.EnsureReadyForPublishing(tour, narration);',"if (!$m(\"S08\")) _tourNarrator.EnsureReadyForPublishing(tour, narration);",2);
