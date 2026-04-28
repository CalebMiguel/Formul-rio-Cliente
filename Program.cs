//Por favor, insira seu nome completo:
Console.WriteLine("Por favor, insira seu nome completo:");

//...
string? name = "";
name = Console.ReadLine();



//Agora qual é seu gênero?
Console.WriteLine("\nAgora insira seu gênero:");

//...
string? genero = "";
bool booleanoDoGenero;

do
{
    genero = Console.ReadLine();

    if (genero.ToLower() == "masculino")
    {
        genero = "Masculino";
        booleanoDoGenero = false;
    }
    else if (genero.ToLower() == "feminino")
    {
        genero = "Feminino";
        booleanoDoGenero = false;
    }
    else
    {
        Console.WriteLine("\nGênero inválido, insira-o novamente.");
        booleanoDoGenero = true;
        continue;
    }

} while (booleanoDoGenero);



//Insira sua idade:
Console.WriteLine("\nInsira sua idade:");
int idade = 0;
bool booleanoDaIdade = false;
string? stringIdade ="";

//...
do
{
   stringIdade = Console.ReadLine();
   booleanoDaIdade = int.TryParse(stringIdade, out idade);

   if (booleanoDaIdade == false)
    {
        Console.WriteLine("\nIdade inválida, insira-o novamente.");
    }

} while (booleanoDaIdade == false);



//Insira seu tamanho:
Console.WriteLine("\nInsira seu tamanho:");
float tamanho = 0;
bool booleanoDoTamanho = false;
string? stringTamanho = "";

//...
do
{
   stringTamanho = Console.ReadLine();
   booleanoDoTamanho = float.TryParse(stringTamanho, out tamanho);

   if (booleanoDoTamanho == false)
    {
        Console.WriteLine("\nTamanho inválido, insira-o novamente.");
    }

} while (booleanoDoTamanho == false);



//Insira seu peso:
Console.WriteLine("\nInsira seu peso:");
float peso = 0;
bool booleanoPeso = false;
string? stringPeso = "";

//...
do
{
   stringPeso = Console.ReadLine();
   booleanoPeso = float.TryParse(stringPeso, out peso);

   if (booleanoPeso == false)
    {
        Console.WriteLine("\nPeso inválido, insira-o novamente.");
    }

} while (booleanoPeso == false);



//Insira seu DDD do seu telefone (11,21,31...):
Console.WriteLine("\nInsira o DDD do seu telefone (11,21,31...):");
//...


//Qual é o seu endereço?
Console.WriteLine("\nAgora insira o seu endereço?");
string? endereço = "";

//...
endereço = Console.ReadLine();


//Formulário:
//Variáveis dos Dados: name, genero, idade, tamanho, peso, endereço
Console.WriteLine("\nFormulário:");
Console.WriteLine("\nTipos de Dados\t\t\tDados");
Console.WriteLine($"Nome Completo:\t\t\t{name}");
Console.WriteLine($"Gênero:       \t\t\t{genero}");
Console.WriteLine($"Idade:        \t\t\t{idade} anos");
Console.WriteLine($"Tamanho:      \t\t\t{tamanho} metros");
Console.WriteLine($"Peso:         \t\t\t{peso} kg");
Console.WriteLine($"Endereço:     \t\t\t{endereço}");