using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class MenuDto
    {
        public int Id { get; set; }
       
        public string MenuTitle { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
    }
}
