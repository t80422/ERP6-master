using ERP6.Models;
using ERP6.Models.DTOs;
using System.Collections.Generic;

namespace ERP6.ViewModels.Bou
{
    public class FormVM
    {
        public Bou10 Bou10 { get; set; }
        public List<Bou20ListDTO> Bou20List { get; set; }
    }
}
