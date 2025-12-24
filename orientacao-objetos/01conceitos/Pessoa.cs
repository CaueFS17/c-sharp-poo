class Pessoa
{ 

  //Atributos

  public string? Nome;

  public int Idade;

  //Método de apresentação

  public void Apresentacao()
  {
     Console.WriteLine($"Ola, meu nome é {Nome}");
  }

  //Método para retornar a situação da idade
  public string VerificarIdade()
  {
    return Idade >= 18 ? "Maior de idade" : "Menor de idade";
  }
}
