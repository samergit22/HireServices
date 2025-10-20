using System.ComponentModel.DataAnnotations;

namespace Graduate.Data.Models
{
    //CV for Techinical + Reviews about him
    public sealed class TechinicalJob : BaseEntity
    {
        public int TechnicalId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal JobHours {  get; set; }
        public decimal TotalCoast { get; set; }
        public string? Description {  get; set; }

    }
}
