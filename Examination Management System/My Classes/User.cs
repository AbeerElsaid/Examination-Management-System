namespace ExaminationManagementSystem
{
    public abstract class User
    {
        public int Id { get; init; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; protected set; }
        protected User(int id, string name, string email, string password, UserRole role)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
            Role = role;
        }
        public override string ToString()
        {
            return $"ID: {Id}\nName: {Name}\nEmail: {Email}\nRole: {Role}";
        }
    }
}