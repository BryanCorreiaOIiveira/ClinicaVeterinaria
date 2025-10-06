using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Microsoft.SqlServer.Server;
using MySql.Data;//Import do MySql
using MySql.Data.MySqlClient;

namespace ClinicaVeterinaria
{
    class AnimalDAO
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTON
        public string dados;
        public string comando;
        public string[] nome;
        public DateTime[] dtNascimento;
        public int[] codigo;
        public int i;//desclaração globol do contador
        public int contador;
        public string msg;
        public decimal[] peso;
        public int[] CodigoRaca;
        public int[] CodigoTutor;

        public AnimalDAO()
        {
            //Conectar com banco
            conexao = new MySqlConnection("server=localhost;DataBase=ClinicaVeterinaria;uid=root;Password=;convert Zero DataTime=True");
            try
            {
                conexao.Open();//Tenta abrir a conexao com o Banco de DAdos
                Console.WriteLine("Conectando Sucesso!");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"ALgo deu errado!\n\n {erro}");
                conexao.Close();//Fechar a conexao
            }//fim do try_catch
        }//fim do contrutor

        public void Inserir(string nome, DateTime dtNascimento, Decimal peso, int CodigoRaca, int CodigoTutor)
        {
            try
            {
                dados = $"(''.'{nome}','{dtNascimento}','{peso}','{CodigoRaca}','{CodigoTutor})";
                comando = $"Insert into categoria(código, nome, dtNascimento, peso, CodigoRaca, CodigoTutor) values{dados}";

                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();// Comando de inserção/ações
                Console.WriteLine($"Inserido com sucesso!) {resultado}");//Visualiação do resultado
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu Errado!\n\n {erro}");
            }//fim do catch
        }//fim do inserir

        public void PreencherVetor()
        {
            String query = "select * from Tutor";//comando SQL para acesso aos dados
            //Instanciar os vetores
            codigo = new int[100];
            nome = new string[100];
            dtNascimento = new DateTime[100];
            peso = new Decimal[100];
            CodigoRaca = new int[100];
            CodigoTutor = new int[100];
            //Realfirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                dtNascimento[i] = new DateTime();
                peso[i] = 0;
                CodigoRaca[i] = 0;
                CodigoTutor[i] = 0;
            }///fim do for

            //Executar o comando no BD
            MySqlCommand coletar = new MySqlCommand(query, conexao);
            //leitura dos dados do banco - por linha
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            //Buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["código"]);
                nome[i] = leitura["nome"] + "";
                dtNascimento[i] = Convert.ToDateTime(leitura["dtNascimento"]);
                peso[i] = Convert.ToDecimal(leitura["peso"]);
                CodigoRaca[i] = Convert.ToInt32(leitura["CodigoRaca"]);
                CodigoTutor[i] = Convert.ToInt32(leitura["CodigoTutor"]);
                i++;//Ande pelo vetor
                contador++;//contar exatamente quantos dados foram inseridos
            }//fim do white

            //fechar a leitura
            leitura.Close();
        }//fim do Preencher

        public string ConsultarTudo()
        {
            //preencher o vetor
            PreencherVetor();
            for (int i = 0; i < contador; i++)
            {
                msg += $"\nCódigo:{this.codigo[i]} \nNome :{nome[i]} \ndtNascimento:{dtNascimento[i]} \npeso:{peso[i]} \nCodigoRaca:{CodigoRaca[i]} \nCodigoTutor:{CodigoTutor[i]}";
            }//fim
            return msg;
        }//fim do método

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (int i = 0; i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"\nCódigo:{this.codigo[i]} \nNome :{nome[i]} \ndtNascimento:{dtNascimento[i]} \n:peso{peso[i]} \nCodigoRaca:{CodigoRaca[i]} \nCodigoTutor:{CodigoTutor[i]}";
                    return msg;
                }//fim do if
            }//fim do método
            return "\n\nCódigo informado não foi encontrando!";
        }//fim do método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update Animal set {campo} = '{novoDado}' where código = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do método

        public string Atualizar(int codigo, string campo, int novoDado)
        {
            try
            {
                string query = $"update Animal set {campo} = '{novoDado}' where código = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do método

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from Tutor where código = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + "dado excluido";
            }//fim do try
            catch (Exception erro)
            {
                return $"algo deu errado\n\n {erro}";
            }//fim do catch
        }//fim do método

    }//fim do classe
}//fim do projeto
