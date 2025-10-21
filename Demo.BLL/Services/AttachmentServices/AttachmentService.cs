using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Demo.BLL.Services.AttachmentServices
{
    public class AttachmentService : IAttachmentService
    {
        


         List<string> AllowedExtension = [".png", ".jpg", ".jpeg"];
        //maxSize = 2 megabyte
        //MegaByte = 1024 KiloByte
        //KiloByte = 1024 Byte

        const int _maxSize = 2_097_152;

        public string? Upload(IFormFile file, string folderName)
        {
            //1. Check Extension
            var extention = Path.GetExtension(file.FileName);//bemo.png
            if (!AllowedExtension.Contains(extention)) return null;

            //2. Check Size 
            if (file.Length == 0 || file.Length > _maxSize) return null;

            //3. Get Located Folder Path

            //var folderPath = "C:\\Route ASP.NEt\\MVC\\Assignment1\\Demo_Assingment Solution\\Route.Demo.Pl\\wwwroot\\Files\\Images\\";
            //var folderPath = $"{Directory.GetCurrentDirectory()}\\wwwroot\\Files\\Images\\";
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" , "Files" , "Images");


            //4. Make Attachment Name Unique -- GUID

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";

            //5. Get File Path

            var filePath = Path.Combine(folderPath, fileName);

            //6. Create File Stream To Copy File[Unmanaged]

            using FileStream fs = new FileStream(filePath, FileMode.Create);

            //7. Use Stream To Copy File 

            file.CopyTo(fs);
            //8. Return FileName To Store In Database
            return fileName;

        }


        public bool Delete(string filepath)
        {

            if (!File.Exists(filepath)) return false;

            File.Delete(filepath);
            return true;

        }

    }
}
