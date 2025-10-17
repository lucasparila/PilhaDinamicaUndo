using PilhaDinamicaUndo;



EditorTexto CriarEditor()
{
    return new EditorTexto();
}

void DigitarNovoTexto(EditorTexto editor)
{
    Console.Clear();
    Console.WriteLine("Digite o texto ");
    string texto = Console.ReadLine()!;
    Mensagem mensagem = new Mensagem(texto);
    editor.Digitar(mensagem);
}
void Defazer(EditorTexto editor)
{
    editor.Desfazer();
}
void exibirPilha(EditorTexto editor)
{
    Console.WriteLine("      Texto      ");
    Console.WriteLine("____________________________________");
    editor.MostrarHistorico();
}

EditorTexto editor = CriarEditor();
string opcao;
do
{
    Console.Clear();
    Console.WriteLine("    EDITOR DE TEXTO    ");
    Console.WriteLine("____________________________________");
    Console.WriteLine("1 - Digitar novo texto");
    Console.WriteLine("2 - Desfazer última ação");
    Console.WriteLine("3 - Mostrar Histórico");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("____________________________________");
    exibirPilha(editor);
    opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "0":
            Console.WriteLine("Saindo...");
            Console.ReadKey();
            break;
        case "1":
            DigitarNovoTexto(editor);
            exibirPilha(editor);
            break;
        case "2":
            Defazer(editor);
            exibirPilha(editor);
            break;
        case "3":
            exibirPilha(editor);
            break;

        default:
            Console.WriteLine("Escolha uma opção váila");
            Console.ReadKey();
            break;
    }

} while (opcao != "0");
