using System;
using StudentTimeManagement.Domain.Entities;
using StudentTimeManagement.Domain.Enums;
using Xunit;

namespace StudentTimeManagement.Tests.Domain
{
    public class TaskCategoryTests
    {
        [Fact]
        public void AcademicTask_ShouldStoreCourseAndAllowNoDeadline()
        {
            var task = new AcademicTask(
                "task-1", "student-1", "Submit report", "", null,
                Priority.High, "Object-Oriented Programming");

            Assert.Equal(Category.Academic, task.Category);
            Assert.Equal("Object-Oriented Programming", task.CourseName);
            Assert.Null(task.Deadline);
            Assert.Contains("Object-Oriented Programming", task.GetDetails());
        }

        [Fact]
        public void WorkTask_ShouldKeepShiftSeparateFromDeadline()
        {
            var task = new WorkTask(
                "task-2", "student-1", "Prepare shift notes", "", null,
                Priority.Medium, "Campus Store",
                new TimeSpan(9, 0, 0), new TimeSpan(17, 0, 0));

            Assert.Equal(Category.Work, task.Category);
            Assert.Null(task.Deadline);
            Assert.Equal(new TimeSpan(9, 0, 0), task.ShiftStart);
            Assert.Equal(new TimeSpan(17, 0, 0), task.ShiftEnd);
            Assert.Equal(TimeSpan.FromHours(3), task.ReminderLeadTime);
        }

        [Fact]
        public void WorkTask_ShouldRejectEqualShiftTimes()
        {
            Assert.Throws<ArgumentException>(() => new WorkTask(
                "task-2", "student-1", "Work", "", null,
                Priority.Medium, "Campus Store",
                new TimeSpan(9, 0, 0), new TimeSpan(9, 0, 0)));
        }

        [Fact]
        public void PersonalTask_ShouldStoreActivityAndRecurrence()
        {
            var task = new PersonalTask(
                "task-3", "student-1", "Exercise", "", null,
                Priority.Low, "Fitness", true);

            Assert.Equal(Category.Personal, task.Category);
            Assert.Equal("Fitness", task.ActivityType);
            Assert.True(task.IsRecurring);
            Assert.Equal(TimeSpan.FromHours(1), task.ReminderLeadTime);
        }

        [Fact]
        public void EventTask_ShouldStoreEventPeriodWithoutUsingItAsDeadline()
        {
            DateTime start = new DateTime(2026, 12, 20, 10, 0, 0);
            DateTime end = start.AddHours(2);

            var task = new EventTask(
                "task-4", "student-1", "Tech Meetup", "", null,
                Priority.High, "Main Hall", start, end);

            Assert.Equal(Category.Event, task.Category);
            Assert.Null(task.Deadline);
            Assert.Equal(start, task.StartTime);
            Assert.Equal(end, task.EndTime);
            Assert.Equal(TimeSpan.FromHours(2), task.ReminderLeadTime);
        }

        [Fact]
        public void EventTask_ShouldRejectEndTimeBeforeStartTime()
        {
            DateTime start = new DateTime(2026, 12, 20, 12, 0, 0);

            Assert.Throws<ArgumentException>(() => new EventTask(
                "task-4", "student-1", "Tech Meetup", "", null,
                Priority.High, "Main Hall", start, start.AddMinutes(-1)));
        }

        [Fact]
        public void OrganisationalTask_ShouldStoreOrganisationAndRole()
        {
            var task = new OrganisationalTask(
                "task-5", "student-1", "Prepare meeting", "", null,
                Priority.Medium, "Student Association", "Treasurer");

            Assert.Equal(Category.Organisational, task.Category);
            Assert.Equal("Student Association", task.OrganisationName);
            Assert.Equal("Treasurer", task.Role);
        }

        [Fact]
        public void TaskCategories_ShouldRejectMissingRequiredSpecificDetails()
        {
            Assert.Throws<ArgumentException>(() => new AcademicTask(
                "task-1", "student-1", "Report", "", null,
                Priority.Medium, " "));

            Assert.Throws<ArgumentException>(() => new PersonalTask(
                "task-3", "student-1", "Exercise", "", null,
                Priority.Low, " ", false));

            Assert.Throws<ArgumentException>(() => new OrganisationalTask(
                "task-5", "student-1", "Meeting", "", null,
                Priority.Medium, "Club", " "));
        }
    }
}
