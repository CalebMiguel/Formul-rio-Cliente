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
int ddd =0;
bool booleanoDoDDD = false;
string? stringDDD = "";

//...
do
{
    stringDDD = Console.ReadLine();
    booleanoDoDDD = int.TryParse(stringDDD, out ddd);

    if (booleanoDoDDD == true)
    {
       switch (ddd)
        {
            case 11:
            break;

            case 12:
            break;

            case 13:
            break;

            case 14:
            break;

            case 15:
            break;

            case 16:
            break;

            case 17:
            break;

            case 18:
            break;

            case 19:
            break;

            case 21:
            break;

            case 22:
            break;

            case 24:
            break;

            case 27:
            break;

            case 28:
            break;

            case 31:
            break;

            case 32:
            break;

            case 33:
            break;

            case 34:
            break;

            case 35:
            break;

            case 37:
            break;

            case 38:
            break;

            case 41:
            break;

            case 42:
            break;

            case 43:
            break;

            case 44:
            break;

            case 45:
            break;

            case 46:
            break;

            case 47:
            break;

            case 48:
            break;

            case 49:
            break;

            case 51:
            break;

            case 53:
            break;

            case 54:
            break;

            case 55:
            break;

            case 61:
            break;

            case 62:
            break;

            case 63:
            break;

            case 64:
            break;

            case 65:
            break;

            case 66:
            break;

            case 67:
            break;

            case 71:
            break;

            case 73:
            break;

            case 74:
            break;

            case 75:
            break;

            case 77:
            break;

            case 79:
            break;

            case 81:
            break;

            case 87:
            break;

            case 82:
            break;

            case 83:
            break;

            case 84:
            break;

            case 85:
            break;

            case 88:
            break;

            case 86:
            break;

            case 89:
            break;

            case 91:
            break;

            case 93:
            break;

            case 94:
            break;

            case 92:
            break;

            case 97:
            break;

            case 95:
            break;

            case 96:
            break;

            case 98:
            break;

            case 99:
            break;

            default:
            Console.WriteLine("\nDDD inválido, insira-o novamente.");
            booleanoDoDDD = false;
            break;

        } 
    }
} while (booleanoDoDDD == false);

//Insira seu número de telefone (sem o DDD):
Console.WriteLine("\nInsira seu número de telefone sem o DDD, exemplo (98542169):");
int numeroDeTelefone = 0;
bool booleanoDoNumeroDeTelefone = false;
string? stringNumeroDeTelefone = "";

//...
do
{
   stringNumeroDeTelefone = Console.ReadLine();
   booleanoDoNumeroDeTelefone = int.TryParse(stringNumeroDeTelefone, out numeroDeTelefone);

   if (booleanoDoNumeroDeTelefone == false)
    {
        Console.WriteLine("\nNúmero de telefone inválido, insira-o novamente.");
    }

} while (booleanoDoNumeroDeTelefone == false);

//Qual é o seu endereço?
Console.WriteLine("\nAgora insira o seu endereço?");
string? endereço = "";

//...
endereço = Console.ReadLine();


//Formulário:
//Variáveis dos Dados: name, genero, idade, tamanho, peso, endereço, ddd, 
Console.WriteLine("\nFormulário:");
Console.WriteLine("\nTipos de Dados\t\t\tDados");
Console.WriteLine($"Nome Completo:\t\t\t{name}");
Console.WriteLine($"Gênero:       \t\t\t{genero}");
Console.WriteLine($"Idade:        \t\t\t{idade} anos");
Console.WriteLine($"Tamanho:      \t\t\t{tamanho} metros");
Console.WriteLine($"Peso:         \t\t\t{peso} kg");
Console.WriteLine($"Telefone:     \t\t\t({ddd}) {numeroDeTelefone}");
Console.WriteLine($"Endereço:     \t\t\t{endereço}\n");