namespace LMS.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        // Business logic methods can go here
        public bool IsEmailValid()
        {
            return !string.IsNullOrEmpty(Email) && Email.Contains("@");
        }
        
        public string GetInitials()
        {
            if (string.IsNullOrEmpty(Name)) return "??";
            var names = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (names.Length >= 2)
                return $"{names[0][0]}{names[1][0]}".ToUpper();
            return names[0][0].ToString().ToUpper();
        }
    }
}