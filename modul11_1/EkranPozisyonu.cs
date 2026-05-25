using System;

namespace modul11_1
{
   public struct EkranPozisyonu
    {
        public int X;
        public int Y;

        public EkranPozisyonu(int x, int y)
        {
            this.X = aralikDenetleX(x);
            this.Y = aralikDenetleY(y);
        }

        public int OkuX() { return X; }
        public void YazX(int yeniX) { this.X = aralikDenetleX(yeniX); }

        private static int aralikDenetleX(int x)
        {
            if (x < 0 || x > 1280) throw new ArgumentOutOfRangeException("X değeri 0-1280 arasında olmalıdır!");
            return x;
        }

        private static int aralikDenetleY(int y)
        {
            if (y < 0 || y > 1024) throw new ArgumentOutOfRangeException("Y değeri 0-1024 arasında olmalıdır!");
            return y;
        }
    }

    public struct EkranPozisyonu2
    {
        private int _x;
        private int _y;

        public EkranPozisyonu2(int x, int y)
        {
            this._x = aralikDenetleX(x);
            this._y = aralikDenetleY(y);
        }

        public int X
        {
            get { return this._x; }
            set { this._x = aralikDenetleX(value); }
        }

        public int Y
        {
            get { return this._y; }
            set { this._y = aralikDenetleY(value); }
        }

        private static int aralikDenetleX(int x)
        {
            if (x < 0 || x > 1280) throw new ArgumentOutOfRangeException("X");
            return x;
        }

        private static int aralikDenetleY(int y)
        {
            if (y < 0 || y > 1024) throw new ArgumentOutOfRangeException("Y");
            return y;
        }
    }

    interface IEkranPozisyonu
    {
        int X { get; set; }
        int Y { get; set; }
    }

    struct EkranPozisyonuArayuz : IEkranPozisyonu
    {
        private int x;
        private int y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }
    }
}