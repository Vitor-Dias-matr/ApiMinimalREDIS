namespace AppRedis.Model;

public class Tarefa
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Descricao { get; set; }
    public bool Concluido { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime? DataConclusao { get; set; }

    public void AtualizarTarefa(string nome, string descricao, bool? concluido = false, DateTime? dataConclusao = null)
    {
        Nome = nome;
        Descricao = descricao;
        Concluido = concluido ?? false;
        DataCadastro = DateTime.Now;
        DataConclusao = dataConclusao;
    }
}