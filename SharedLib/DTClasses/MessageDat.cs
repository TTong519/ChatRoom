using SharedLib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharedLib.DTClasses
{
    public class MessageDat
    {
        public Room Room { get; set; }
        public User User { get; set; }
        public string Content { get; set; }
    }
}