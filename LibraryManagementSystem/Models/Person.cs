namespace LibraryManagementSystem.Models
{
    /// <summary>Base class for any person in the system (abstraction + inheritance).</summary>
    public abstract class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public abstract string Role { get; }

        public override string ToString() => $"{Name} ({Role})";
    }
}
