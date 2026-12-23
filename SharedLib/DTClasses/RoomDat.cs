using SharedLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedLib.DTClasses
{
    public class RoomDat
    {
        public string RoomName { get; set; }
        public string Description { get; set; }
        public User User { get; set; }
    }
}
