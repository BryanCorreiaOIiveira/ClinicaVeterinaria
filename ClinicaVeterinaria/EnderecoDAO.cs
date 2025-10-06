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
    class EnderecoDAO
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTON
        public string dados;
        public string comando;
        public string[] descricao;
        public string especie;
        public int[] codigo;
        public int i;//desclaração globol do contador
        public int contador;
        public string msg;
        public string[] logradouro;
        public int[] numero;
        public string[] bairro;
        public string[] cidade;
        public string[] estado;
        public string[] pais;
        public string[] cep;

        public EnderecoDAO()
        {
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

        public void Inserir(string logradouro, int numero, string bairro, string cidade, string estado, string pais, string cep)
        {
            try
            {
                dados = $"('','{logradouro}','{numero}','{bairro}','{cidade}','{estado}','{pais}','{cep}')";
                comando = $"Insert into categoria(código, logradouro, numero, bairro, cidade, estado, pais, cep) values{dados}";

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
            String query = "select * from categoria";//comando SQL para acesso aos dados
            //Instanciar os vetores
            codigo = new int[100];
            logradouro = new string[100];
            numero = new int[100];
            bairro = new string[100];
            cidade = new string[100];
            estado = new string[100];
            pais = new string[100];
            cep = new string[100];

            //Realfirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                logradouro[i] = "";
                numero[i] = 0;
                bairro[i] = "";
                cidade[i] = "";
                estado[i] = "";
                pais[i] = "";
                cep[i] = "";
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
                logradouro[i] = leitura["logradouro"] + "";
                numero[i] = Convert.ToInt32(leitura["numero"]);
                bairro[i] = leitura["bairro"] + "";
                cidade[i] = leitura["cidade"] + "";
                estado[i] = leitura["estado"] + "";
                pais[i] = leitura["pais"] + "";
                cep[i] = leitura["cep"] + "";
                i++;//Ande pelo vetor
                contador++;//contar exatamente quantos dados foram inseridos
            }//fim do white

            //fechar a leitura
            leitura.Close();
        }//fim do preencher

        public string ConsultarTudo()
        {
            //preencher o vetor
            PreencherVetor();
            for (int i = 0; i < contador; i++)
            {
                msg += $"\nCódigo:{this.codigo[i]} \nLogradouro :{logradouro[i]} \nNúmero:{numero[i]} \nBairro:{bairro[i]} \nCidade:{cidade[i]} \nEstado:{estado[i]} \nPais:{pais[i]} \nCep:{cep[i]} ";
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
                    msg = $"\nCódigo:{this.codigo[i]} \nLogradouro :{logradouro[i]} \nNúmero:{numero[i]} \nBairro:{bairro[i]} \nCidade:{cidade[i]} \nEstado:{estado[i]} \nPais:{pais[i]} \nCep:{cep[i]} ";
                    return msg;
                }//fim do if
            }//fim do método
            return "\n\nCódigo informado não foi encontrando!";
        }//fim do método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update Endereco set {campo} = '{novoDado}' where código = '{codigo}'";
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
                string query = $"update endereco set {campo} = '{novoDado}' where código = '{codigo}'";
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
                string query = $"delete from endereco where código = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + "dado excluido";
            }//fim do try
            catch (Exception erro)
            {
                return $"algo deu errado\n\n {erro}";
            }//fim do catch
        }//fim do método

    }//fim  do classe
}// fim do Projeto

