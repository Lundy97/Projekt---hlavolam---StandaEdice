using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace Projekt___hlavolam
{
    public class PuzzleBoard
    {
        public int Size { get; }
        private Tile[,] tiles;
        private Random rnd = new Random();
        public int Moves { get; private set; }

        public event EventHandler OnMove;
        public event EventHandler OnSolved;

        public PuzzleBoard(BitmapSource source, int size)
        {
            Size = size;
            CreateTiles(source);
            Moves = 0;
        }

        private void CreateTiles(BitmapSource source)
        {
            tiles = new Tile[Size, Size];
            int w = source.PixelWidth;
            int h = source.PixelHeight;
            int tileW = Math.Max(1, w / Size);
            int tileH = Math.Max(1, h / Size);

            int index = 0;
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    index++;
                    bool isLast = (r == Size - 1 && c == Size - 1);
                    if (isLast)
                    {
                        tiles[r, c] = Tile.CreateEmpty(r, c);
                    }
                    else
                    {
                        var rect = new System.Windows.Int32Rect(c * tileW, r * tileH, tileW, tileH);
                        var cb = new CroppedBitmap(source, rect);
                        tiles[r, c] = new Tile(r, c, index - 1, cb);
                    }
                }
            }
        }

        public Tile GetTileAt(int r, int c) => tiles[r, c];

        public (int row, int col) FindEmptyPosition()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (tiles[r, c].IsEmpty) return (r, c);
            return (-1, -1);
        }

        public bool IsNeighbor(int r1, int c1, int r2, int c2)
        {
            return (Math.Abs(r1 - r2) == 1 && c1 == c2) || (Math.Abs(c1 - c2) == 1 && r1 == r2);
        }

        public bool TryMoveTile(Tile tile)
        {
            var emptyPos = FindEmptyPosition();
            if (IsNeighbor(tile.Row, tile.Col, emptyPos.row, emptyPos.col))
            {
                Swap(tile.Row, tile.Col, emptyPos.row, emptyPos.col);
                Moves++;
                OnMove?.Invoke(this, EventArgs.Empty);
                if (IsSolved()) OnSolved?.Invoke(this, EventArgs.Empty);
                return true;
            }
            return false;
        }

        private void Swap(int r1, int c1, int r2, int c2)
        {
            var tmp = tiles[r1, c1];
            tiles[r1, c1] = tiles[r2, c2];
            tiles[r2, c2] = tmp;

            tiles[r1, c1].Row = r1; tiles[r1, c1].Col = c1;
            tiles[r2, c2].Row = r2; tiles[r2, c2].Col = c2;
        }

        private List<(int row, int col)> GetNeighbors(int r, int c) //použito ai
        {
            var list = new List<(int, int)>();
            if (r > 0) list.Add((r - 1, c));
            if (r < Size - 1) list.Add((r + 1, c));
            if (c > 0) list.Add((r, c - 1));
            if (c < Size - 1) list.Add((r, c + 1));
            return list;
        }

        public async Task ShuffleAsync(int moves, int delayMs = 1, Action<int> progress = null)
        {
            for (int i = 0; i < moves; i++)
            {
                var empty = FindEmptyPosition();
                var neighbors = GetNeighbors(empty.row, empty.col);
                var pick = neighbors[rnd.Next(neighbors.Count)];
                Swap(empty.row, empty.col, pick.row, pick.col);
                progress?.Invoke(i + 1);
                if (delayMs > 0) await Task.Delay(delayMs);
            }
            Moves = 0;
            OnMove?.Invoke(this, EventArgs.Empty);
        }

        public bool IsSolved() //použito ai
        {
            int expected = 0;
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    var t = tiles[r, c];
                    if (r == Size - 1 && c == Size - 1)
                    {
                        if (!t.IsEmpty) return false;
                    }
                    else
                    {
                        if (t.OriginalIndex != expected) return false;
                    }
                    expected++;
                }
            }
            return true;
        }
    }
}
