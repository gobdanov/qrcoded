using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace common.Models.DTO
{
    public class UserCreateTokenDTO
    {
        public int UserId { get; set; }
        public string SecretKey { get; set; }
    }
}
