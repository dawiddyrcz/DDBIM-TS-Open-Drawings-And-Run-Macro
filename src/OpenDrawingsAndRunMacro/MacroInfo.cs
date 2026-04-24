using System;

namespace OpenDrawingsAndRunMacro
{
    internal class MacroInfo : IComparable
    {
        public string FileName { get; }
        public string FullPath { get; }
        public string RelativePath { get; }

        public MacroInfo(string path)
        {
            FullPath = path ?? throw new ArgumentNullException(nameof(path));
            FileName = System.IO.Path.GetFileName(path);
            var directoryPath = System.IO.Path.GetDirectoryName(path);
            var directoryInfo = new System.IO.DirectoryInfo(directoryPath);
            var directoryName = directoryInfo.Name;
            RelativePath = System.IO.Path.Combine("..", directoryName, FileName);
        }

        public override string ToString()
        {
            return FileName;
        }

        public override bool Equals(object obj)
        {
            if (obj is MacroInfo macroInfo)
                return this.FullPath.Equals(macroInfo.FullPath, StringComparison.InvariantCulture);

            return false;
        }

        public override int GetHashCode()
        {
            return FullPath.GetHashCode();
        }

        public int CompareTo(object obj)
        {
            if (obj is MacroInfo macroInfo)
                return this.FileName.CompareTo(macroInfo.FileName);

            return 0;
        }
    }
}
