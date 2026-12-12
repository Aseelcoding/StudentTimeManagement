using System;
using StudentTimeManagement.Domain.Enums;

namespace StudentTimeManagement.Domain.Entities
{
    public sealed class OrganisationalTask : TaskItem
    {
        public string OrganisationName { get; private set; }
        public string Role { get; private set; }

        public override Category Category
        {
            get { return Category.Organisational; }
        }

        public OrganisationalTask(
            string taskId,
            string ownerId,
            string title,
            string description,
            DateTime? deadline,
            Priority manualPriority,
            string organisationName,
            string role)
            : base(taskId, ownerId, title, description, deadline, manualPriority)
        {
            if (string.IsNullOrWhiteSpace(organisationName))
                throw new ArgumentException("Organisation name cannot be empty.", "organisationName");

            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Role cannot be empty.", "role");

            OrganisationName = organisationName.Trim();
            Role = role.Trim();
        }

        public override string GetDetails()
        {
            return "Organisation: " + OrganisationName + " | Role: " + Role;
        }
    }
}
