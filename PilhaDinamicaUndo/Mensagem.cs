using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PilhaDinamicaUndo
{
    public class Mensagem
    {
        private string Texto {  get; set; }
        public Mensagem Proximo {  get; set; }

        public Mensagem(string mensagem) { 

            this.Texto = mensagem;
            this.Proximo = null;
        }


        public override string ToString()
        {
            return this.Texto;
        }                             
    }
}
