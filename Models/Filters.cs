using System.ComponentModel.DataAnnotations;

namespace M16FrontEnd.Models
{
    public class Filters
    {
        [Display(Name = "شماره م۱۶")]
        [Required(ErrorMessage = "شماره  م۱۶ الزامی است")]
        //[StringLength(4, MinimumLength = 4, ErrorMessage = "{0} باید ۴ رقم باشد")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "{0} باید دقیقاً ۴ رقم باشد")]
        public string Number { get; set; }

        [Required(ErrorMessage = "نام اداره الزامی است")]
        public string Organization { get; set; }

        [Required(ErrorMessage = "نوع وجه الزامی است")]
        public string SelectedFundTypeId { get; set; }

        [Required(ErrorMessage = "موقعیت الزامی است")]
        public string SelectedLocationId { get; set; }
    }
}
