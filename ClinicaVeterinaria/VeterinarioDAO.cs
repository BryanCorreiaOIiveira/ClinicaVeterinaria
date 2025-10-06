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
    class VeterinarioDAO
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTON
        public string dados;
        public string comando;
        public long[] CRMV;
        public string[] especialidade ;
        public int[] codigo;
        public int i;//desclaração globol do contador
        public int contador;
        public string msg;
        public string[] turno;
        public string[] telefone;
        public int[] CodigoEndereco;

        public VeterinarioDAO() 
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

        public void Inserir(string CRMV, string Especialidade, string turno, string telefone, int CodigoEndereco)
        {
            try
            {
                dados = $"(''.'{CRMV}','{Especialidade}','{turno}','{telefone}','{CodigoEndereco})";
                comando = $"Insert into categoria(código, CRMV, Especialiadade, turno, telefone, CodigoEndereco) values{dados}";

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
            CRMV = new long[100];
            especialidade = new string[100];
            telefone = new string[100];
            turno = new string[100];
            CodigoEndereco = new int[100];
            //Realfirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                CRMV[i] = 0;
                especialidade[i] = "";
                turno[i] = "";
                telefone[i] = "";
                CodigoEndereco[i] = 0;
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
                CRMV[i] = Convert.ToInt32(leitura["CRMV"]);
                especialidade[i] = leitura["especialidade"] + "";
                turno[i] = leitura["Turno"] + "";
                telefone[i] = leitura["Telefone"] + "";
                CodigoEndereco[i] = Convert.ToInt32(leitura["CodigoEndereco"]);
                i++;//Ande pelo vetor
                contador++;//contar exatamente quantos dados foram inseridos
            }//fim do white

            //fechar a leitura
            leitura.Close();
        }//fim do preencher

        }//fim do classe
    }//fim do projeto
