using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheFirstKing.Domain.Calendar;

namespace TheFirstKing.Tests.EditMode.Calendar
{
    public sealed class GameCalendarTests
    {
        private const int TotalDays = 60;

        [Test]
        public void Constructor_ValidArguments_StartsOnFirstDay()
        {
            var calendar = new GameCalendar(Array.Empty<IDayTickable>(), TotalDays);

            Assert.That(calendar.CurrentDay, Is.EqualTo(GameCalendar.FirstDay));
            Assert.That(calendar.TotalDays, Is.EqualTo(TotalDays));
            Assert.That(calendar.IsTimeUp, Is.False);
        }

        [Test]
        public void Constructor_NullTickables_ThrowsArgumentNull()
        {
            Assert.Throws<ArgumentNullException>(() => new GameCalendar(null, TotalDays));
        }

        [Test]
        public void Constructor_NullTickableInList_ThrowsArgument()
        {
            Assert.Throws<ArgumentException>(() => new GameCalendar(new IDayTickable[] { null }, TotalDays));
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void Constructor_TotalDaysBelowOne_ThrowsArgumentOutOfRange(int totalDays)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameCalendar(Array.Empty<IDayTickable>(), totalDays));
        }

        [Test]
        public void TryAdvanceDay_TimeNotUp_ReturnsTrueAndIncrementsDay()
        {
            var calendar = new GameCalendar(Array.Empty<IDayTickable>(), TotalDays);

            bool advanced = calendar.TryAdvanceDay();

            Assert.That(advanced, Is.True);
            Assert.That(calendar.CurrentDay, Is.EqualTo(2));
        }

        [Test]
        public void TryAdvanceDay_TickablesRegisteredOutOfOrder_RunsThemInPhaseOrder()
        {
            var executed = new List<DayPhase>();
            var tickables = new[]
            {
                new FakeDayTickable(DayPhase.EndConditions, _ => executed.Add(DayPhase.EndConditions)),
                new FakeDayTickable(DayPhase.Production, _ => executed.Add(DayPhase.Production)),
                new FakeDayTickable(DayPhase.EnemyGrowth, _ => executed.Add(DayPhase.EnemyGrowth)),
                new FakeDayTickable(DayPhase.Construction, _ => executed.Add(DayPhase.Construction)),
                new FakeDayTickable(DayPhase.Training, _ => executed.Add(DayPhase.Training))
            };
            var calendar = new GameCalendar(tickables, TotalDays);

            calendar.TryAdvanceDay();

            Assert.That(executed, Is.EqualTo(new[]
            {
                DayPhase.Construction,
                DayPhase.Production,
                DayPhase.Training,
                DayPhase.EnemyGrowth,
                DayPhase.EndConditions
            }));
        }

        [Test]
        public void TryAdvanceDay_TickablesWithSamePhase_KeepsRegistrationOrder()
        {
            var executed = new List<string>();
            var tickables = new[]
            {
                new FakeDayTickable(DayPhase.Production, _ => executed.Add("First")),
                new FakeDayTickable(DayPhase.Construction, _ => executed.Add("Construction")),
                new FakeDayTickable(DayPhase.Production, _ => executed.Add("Second"))
            };
            var calendar = new GameCalendar(tickables, TotalDays);

            calendar.TryAdvanceDay();

            Assert.That(executed, Is.EqualTo(new[] { "Construction", "First", "Second" }));
        }

        [Test]
        public void TryAdvanceDay_DuringTick_PassesNewDayWhileCurrentDayIsStillPrevious()
        {
            GameCalendar calendar = null;
            int receivedDay = 0;
            int currentDayDuringTick = 0;
            var tickable = new FakeDayTickable(DayPhase.Production, newDay =>
            {
                receivedDay = newDay;
                currentDayDuringTick = calendar.CurrentDay;
            });
            calendar = new GameCalendar(new[] { tickable }, TotalDays);

            calendar.TryAdvanceDay();

            Assert.That(receivedDay, Is.EqualTo(2));
            Assert.That(currentDayDuringTick, Is.EqualTo(1));
        }

        [Test]
        public void TryAdvanceDay_TimeNotUp_RaisesDayAdvancedAfterAllTickables()
        {
            var executed = new List<string>();
            var tickable = new FakeDayTickable(DayPhase.EndConditions, _ => executed.Add("Tickable"));
            var calendar = new GameCalendar(new[] { tickable }, TotalDays);
            calendar.DayAdvanced += newDay => executed.Add($"DayAdvanced {newDay}");

            calendar.TryAdvanceDay();

            Assert.That(executed, Is.EqualTo(new[] { "Tickable", "DayAdvanced 2" }));
        }

        [Test]
        public void TryAdvanceDay_OnLastDay_MarksTimeAsUp()
        {
            var calendar = new GameCalendar(Array.Empty<IDayTickable>(), 3);
            calendar.TryAdvanceDay();
            calendar.TryAdvanceDay();
            Assert.That(calendar.CurrentDay, Is.EqualTo(3));
            Assert.That(calendar.IsTimeUp, Is.False);

            bool advanced = calendar.TryAdvanceDay();

            Assert.That(advanced, Is.True);
            Assert.That(calendar.IsTimeUp, Is.True);
        }

        [Test]
        public void TryAdvanceDay_TimeAlreadyUp_ReturnsFalseAndChangesNothing()
        {
            int tickCount = 0;
            int eventCount = 0;
            var tickable = new FakeDayTickable(DayPhase.Production, _ => tickCount++);
            var calendar = new GameCalendar(new[] { tickable }, 1);
            calendar.TryAdvanceDay();
            calendar.DayAdvanced += _ => eventCount++;
            int dayWhenTimeWasUp = calendar.CurrentDay;

            bool advanced = calendar.TryAdvanceDay();

            Assert.That(advanced, Is.False);
            Assert.That(calendar.CurrentDay, Is.EqualTo(dayWhenTimeWasUp));
            Assert.That(tickCount, Is.EqualTo(1));
            Assert.That(eventCount, Is.EqualTo(0));
        }

        [Test]
        public void TryAdvanceDay_CalledByTickable_ThrowsInvalidOperation()
        {
            GameCalendar calendar = null;
            var tickable = new FakeDayTickable(DayPhase.Production, _ => calendar.TryAdvanceDay());
            calendar = new GameCalendar(new[] { tickable }, TotalDays);

            Assert.Throws<InvalidOperationException>(() => calendar.TryAdvanceDay());
        }
    }
}
