using System;

namespace VitaCoreAI.Entities
{
    public abstract class TemelVarlik
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}