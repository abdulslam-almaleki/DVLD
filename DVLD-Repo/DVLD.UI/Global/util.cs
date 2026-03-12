using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Global
{
    public class util
    {
        public static string GenerateGuid()
        {

            return Guid.NewGuid().ToString();
        }
        public static bool CreateFolderNotExists(string FolderName)
        {
            if (!Directory.Exists(FolderName))
            {
                try
                {
                    Directory.CreateDirectory(FolderName);
                    return true;
                }
                catch
                {
                    MessageBox.Show("Error Creating File!!");
                    return false;
                }
            }
            else { return true; }

        }
        public static string ReplaceFilenameWithGuid(string Filename)
        {
            try
            {
                FileInfo fi = new FileInfo(Filename);
                string ex = fi.Extension;
                
                if (fi.Exists)
                {
                    return GenerateGuid() + ex;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return "";

        }
        public static bool CopyImageToProjectFolderImages(ref string FileName)
        {
            string DestFolder = @"C:\Users\MC\Desktop\PeopleImages\";
            

            if (!CreateFolderNotExists(DestFolder))
            {
                return false;
            }

            string DestFile = DestFolder + ReplaceFilenameWithGuid(FileName);
            try
            {
                File.Copy(FileName, DestFile, true);
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message);
                return false;
            }
            FileName = DestFile;
            return true;
        }
        public static bool IsDigit(string str)
        {
            foreach(char ch in str)
            {
                if (!char.IsDigit(ch))
                {
                    return false ;
                }
            }
            return true;
        }
    }
}
