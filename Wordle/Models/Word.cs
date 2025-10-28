using System.ComponentModel.DataAnnotations;

namespace Wordle.Models;

    public class Word
    {
        public int Id { get; set; }
        public string letters { get; set; }
        public int length { get; set; }
        public DateTime created { get; set; }
    }

