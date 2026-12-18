using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace DataEntity
{
    public abstract class BaseModel : INotifyPropertyChanged, IDataErrorInfo
    {
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            if (propertyName != nameof(IsValid))
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsValid)));
        }

        public IReadOnlyList<ValidationResult> GetValidationResults()
        {
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(this, new ValidationContext(this), results, validateAllProperties: true);
            return results;
        }

        [NotMapped]
        public bool IsValid => GetValidationResults().Count == 0;

        string IDataErrorInfo.Error => string.Join(Environment.NewLine,
            GetValidationResults().Select(r => r.ErrorMessage));

        string IDataErrorInfo.this[string propertyName] =>
            string.Join(Environment.NewLine, GetValidationResults()
                .Where(r => r.MemberNames.Contains(propertyName))
                .Select(r => r.ErrorMessage));
    }
}