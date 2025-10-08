
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;

String nomeAluno = "mari";
int notaGeral = 85;
double mediaExigida = 70.0;

const int CARGA_HORARIA = 60;
double notadouble = Convert.ToDouble(notaGeral);

Console.WriteLine("Exibir o nome do Aluno, e a nota Geral:");
Console.ReadLine();
void ExibirCargaHoraria()
{
    Console.WriteLine($"Carga Horaria: 60");
}
string ObterStatusPadrao()
{
    return ("em progresso");
}
bool VerificarAprovacao(int nota, double media)
{
    if (nota >= media)
    {
      return true;
    } 
    else
    {
        return false;
    } 
    if (nota >= media)
    {

    }
}

