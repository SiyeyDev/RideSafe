using System.Collections.Generic;
using NUnit.Framework;
using RideSafe.Encounters;

namespace RideSafe.Encounters.Tests
{
    public class EncounterRunTests
    {
        private static EncounterRun InConflict()
        {
            var run = new EncounterRun(RunMode.Training, 0.6f);
            run.Arm();
            run.CueShown();
            run.ActorInConflict(true);
            return run;
        }

        [Test]
        public void Contact_closer_than_the_threshold_freezes_the_conflict()
        {
            EncounterRun run = InConflict();

            Assert.That(run.Tick(0.5f), Is.True);
            Assert.That(run.Phase, Is.EqualTo(EncounterPhase.Frozen));
        }

        [Test]
        public void Contact_farther_than_the_threshold_does_not_freeze()
        {
            EncounterRun run = InConflict();

            Assert.That(run.Tick(2f), Is.False);
            Assert.That(run.Phase, Is.EqualTo(EncounterPhase.Conflict));
        }

        [Test]
        public void A_passed_encounter_never_freezes()
        {
            EncounterRun run = InConflict();
            run.ActorCleared();

            Assert.That(run.Tick(0f), Is.False);
            Assert.That(run.Phase, Is.EqualTo(EncounterPhase.Passed));
        }

        [Test]
        public void An_unarmed_encounter_never_freezes()
        {
            var run = new EncounterRun(RunMode.Training, 0.6f);

            Assert.That(run.Tick(0f), Is.False);
        }

        [Test]
        public void A_broken_rule_freezes_while_approaching()
        {
            var run = new EncounterRun(RunMode.Training, 0.6f);
            run.Arm();

            Assert.That(run.BreakRule(), Is.True);
            Assert.That(run.Phase, Is.EqualTo(EncounterPhase.Frozen));
        }

        [Test]
        public void A_broken_rule_does_nothing_before_arming_or_after_passing()
        {
            var idle = new EncounterRun(RunMode.Training, 0.6f);
            EncounterRun passed = InConflict();
            passed.ActorCleared();

            Assert.That(idle.BreakRule(), Is.False);
            Assert.That(passed.BreakRule(), Is.False);
        }

        [Test]
        public void Reset_after_freezing_goes_back_to_idle()
        {
            EncounterRun run = InConflict();
            run.Tick(0f);

            run.Reset();

            Assert.That(run.Phase, Is.EqualTo(EncounterPhase.Idle));
        }

        [Test]
        public void Phase_changes_are_announced_once_each()
        {
            var run = new EncounterRun(RunMode.Training, 0.6f);
            var seen = new List<EncounterPhase>();
            run.PhaseChanged += seen.Add;

            run.Arm();
            run.Arm();
            run.CueShown();

            Assert.That(seen, Is.EqualTo(new[] { EncounterPhase.Approach, EncounterPhase.Cue }));
        }
    }
}
