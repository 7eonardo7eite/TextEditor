Menu();

// Método para exibir o menu de opções
static void Menu(){
    Console.Clear();
    Console.WriteLine("O que você deseja fazer?");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("1 - Abrir um arquivo");
    Console.WriteLine("2 - Criar um arquivo");

    int opcao = int.Parse(Console.ReadLine());

    switch (opcao){
        case 0: Environment.Exit(0); break;
        case 1: Abrir(); break;
        case 2: Editar(); break;
        default: Menu(); break;
    }
}

// Método para perguntar se o usuário deseja continuar no Editor de Texto
static void PreMenu()
{
    Console.WriteLine("Gostaria de continuar no Editor de Texto?");
    Console.WriteLine("1 - Sim");
    Console.WriteLine("2 - Não");

    int opcao2 = int.Parse(Console.ReadLine());

    switch (opcao2)
    {
        case 1: Menu(); break;
        case 2: Environment.Exit(0); break;
        default: PreMenu(); break;
    }
}

// Método para abrir um arquivo
static void Abrir(){
    Console.Clear();
    Console.WriteLine("Qual o caminho do arquivo?");
    string caminho = Console.ReadLine();

    using(StreamReader arquivo = new StreamReader(caminho))
    {
        Console.WriteLine(arquivo.ReadToEnd());
    }

    Console.WriteLine("");
    PreMenu();
}

// Método para criar 
static void Editar(){
    Console.Clear();
    Console.WriteLine("Digite seu texto abaixo (ESC para sair)");
    Console.WriteLine("----------------------------------");

    string texto = "";

    while(Console.ReadKey().Key != ConsoleKey.Escape)
    {
        texto += Console.ReadLine();
        texto += Environment.NewLine;
    }

    Console.Write(texto);
    Salvar(texto);
}

static void Salvar (string texto)
{
    Console.WriteLine("Qual caminho para salvar o arquivo?");
    var caminho = Console.ReadLine();

    using (StreamWriter arquivo = new StreamWriter(caminho))
    {
        arquivo.WriteLine(texto);
    }

    Console.WriteLine($"Arquivo {caminho} salvo com sucesso!");
    Console.ReadLine();
    PreMenu();
}