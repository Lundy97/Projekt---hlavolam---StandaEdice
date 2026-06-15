using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;

namespace Projekt___hlavolam
{
    public class Tile
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public int OriginalIndex { get; }
        public bool IsEmpty { get; }
        public ImageSource Image { get; }

        public Tile(int row, int col, int originalIndex, ImageSource image)
        {
            Row = row; 
            Col = col; 
            OriginalIndex = originalIndex; 
            Image = image; 
            IsEmpty = false;
        }

        private Tile(int row, int col)
        {
            Row = row; 
            Col = col; 
            IsEmpty = true; 
            OriginalIndex = -1; 
            Image = null;
        }

        public static Tile CreateEmpty(int row, int col) => new Tile(row, col);
    }
}
