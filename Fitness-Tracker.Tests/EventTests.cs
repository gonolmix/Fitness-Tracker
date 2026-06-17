using Fitness_Tracker.Infrastructure.Tracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_Tracker.Tests
{
    public class EventTests
    {
        [Fact]
        public void ProgressTracker_UpdateProgress_FiresEventWhenGoalReached()
        {
            var tracker = new ProgressTracker(500.0);
            bool eventFired = false;

            tracker.GoalReached += (sender, calories) => eventFired = true;
            tracker.UpdateProgress(600.0);

            Assert.True(eventFired);
        }

        [Fact]
        public void ProgressTracker_UpdateProgress_DoesNotFireEventWhenGoalNotReached()
        {
            var tracker = new ProgressTracker(500.0);
            bool eventFired = false;

            tracker.GoalReached += (sender, calories) => eventFired = true;
            tracker.UpdateProgress(400.0);

            Assert.False(eventFired);
        }

        [Fact]
        public void ProgressTracker_UpdateProgress_FiresEventOnlyOnce()
        {
            var tracker = new ProgressTracker(500.0);
            int eventCount = 0;

            tracker.GoalReached += (sender, calories) => eventCount++;
            tracker.UpdateProgress(600.0);
            tracker.UpdateProgress(700.0);
            tracker.UpdateProgress(800.0);

            Assert.Equal(1, eventCount);
        }

        [Fact]
        public void ProgressTracker_Reset_AllowsEventToFireAgain()
        {
            var tracker = new ProgressTracker(500.0);
            int eventCount = 0;

            tracker.GoalReached += (sender, calories) => eventCount++;

            tracker.UpdateProgress(600.0);
            Assert.Equal(1, eventCount);

            tracker.Reset();
            tracker.UpdateProgress(600.0);
            Assert.Equal(2, eventCount);
        }

        [Fact]
        public void ProgressTracker_UpdateProgress_FiresEventExactlyAtThreshold()
        {
            var tracker = new ProgressTracker(500.0);
            bool eventFired = false;

            tracker.GoalReached += (sender, calories) => eventFired = true;
            tracker.UpdateProgress(500.0);

            Assert.True(eventFired);
        }

        [Fact]
        public void ProgressTracker_UpdateProgress_DoesNotFireBelowThreshold()
        {
            var tracker = new ProgressTracker(500.0);
            bool eventFired = false;

            tracker.GoalReached += (sender, calories) => eventFired = true;
            tracker.UpdateProgress(499.99);

            Assert.False(eventFired);
        }
    }
}
