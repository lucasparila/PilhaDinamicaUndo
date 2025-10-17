using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PilhaDinamicaUndo
{
    public class PilhaDinamica
    {
        
            private Mensagem Head { get; set; }
            private int Topo { get; set; }

            public PilhaDinamica()
            {
                Head = null;
                Topo = 0;
            }

            public bool PilhaVazia()
            {
                return Head is null;
            }

            public bool PilhaCheia()
            {
                return Topo == 10;
            }
            public void InserirHistorico(Mensagem mensagem)
            {
                if (this.PilhaVazia())
                {
                    this.Head = mensagem; 
                }
                else
                {
                    mensagem.Proximo = Head;
                    Head = mensagem;  
                 }




               }

            public void Push(Mensagem mensagem)
            {
                if (this.PilhaVazia())
                {
                    this.Head = mensagem;
                    Topo++;
                }
                else if(!PilhaCheia())
                {
                    mensagem.Proximo = Head;
                    Head = mensagem;
                    Topo++;
                }
                else
                {
                Console.WriteLine("Pilha cheia");
                }

            }

            public Mensagem retornoTopo()
            {
                return Head;
            }

            public Mensagem Pop()
            {
                Mensagem mensagem = null;
                if (!this.PilhaVazia())
                {
                    mensagem = Head;
                    Head = Head.Proximo;
                Topo--;
                }
                return mensagem;
            }

            public void ExibirPilha()
            {
                if (!this.PilhaVazia())
                {
                    Mensagem aux = Head;
                    while (aux != null)
                    {
                        Console.WriteLine(aux.ToString());
                        aux = aux.Proximo;
                    }
                }
                else
                {
                    Console.WriteLine("Pilha Vazia");
                }
            }
        }
   }

