using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projCoisasMVC
{
    internal class Coisas
    {
        private Coisa[] asCoisas;
        private int max;
        private int qtde;

        public int Max { get => max; }
        public int Qtde { get => qtde; }
        public Coisa[] AsCoisas { get => asCoisas; }

        public Coisas(int max)
        {
            this.max = max;
            this.qtde = 0;
            this.asCoisas = new Coisa[max];
            for(int i = 0; i<max; ++i)
            {
                this.asCoisas[i] = new Coisa();
            }
        }

        public string mostrar()
        {
            string ret = "";
            foreach(Coisa coisa in asCoisas)
            {
                if (coisa.Id != -1)
                {
                    ret += coisa.ToString();
                }
            }   
            /*
            for (int i = 0; i < max; ++i)
            {
                ret += this.asCoisas[i].ToString();
            }
            */
            return ret;
        }

        public bool adicionar(Coisa c)
        {
            bool podeAdicionar = (this.qtde < this.max);
            if (podeAdicionar) 
                this.asCoisas[this.qtde++] = c;
            return podeAdicionar;
        }

        public Coisa pesquisar(Coisa c) 
        {
            Coisa coisaAchada = new Coisa();
            foreach(Coisa coisa in this.asCoisas)
            {
                if (coisa.Equals(c))
                {
                    coisaAchada = coisa;
                    break;
                }
            }
            /*
            int i = 0;
            while (i < this.max && this.asCoisas[i].Id != c.Id)
            {
                ++i;
            }
            if (i < this.max)
            {
                coisaAchada = this.asCoisas[i];
            }
            */
            return coisaAchada;
        }

        public bool remover(Coisa c)
        {
            int j;
            bool podeRemover = (pesquisar(c).Id != -1);
            if (podeRemover)
            {
                int i = 0;
                while (i < this.max && this.asCoisas[i].Id != c.Id)
                {
                    ++i;
                }
                for(j=i;j<this.max-1; ++j)
                {
                    this.asCoisas[j] = this.asCoisas[j+1];
                }
                this.asCoisas[j] = new Coisa();
                this.qtde--;
            }
            return podeRemover;
        }

        public Coisa atualizar(Coisa c)
        {
            // Esse problema é teu!!!!
            return new Coisa();
        }


    }
}
