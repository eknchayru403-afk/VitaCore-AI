using System;

namespace VitaCoreAI.Shared.Models
{
    public abstract class TemelVarlik
    {
        public int Id { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}