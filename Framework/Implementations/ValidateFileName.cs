using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Implementations
{
    public static class ValidateFileName
    {
        public static bool CheckFileName(this string FileName)
        {
            if (FileName==null)
            {
                return false;
            }
            FileName = FileName.Trim().ToLower();
            if (FileName.Contains(".php")|| FileName.Contains(".asp") || FileName.Contains(".ascx"))
            {
                return false ;
            }
            return true;
        }
        public static string ToUniqueFileName(this string FileName)
        {
           return Guid.NewGuid().ToString().Replace("-","_")+FileName;
        }
    }
}

