using MySql.Data.MySqlClient;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Escola
{
    public partial class MainWindow : Window
    {
       
        private string strConexao = "Server=localhost;Database=Escola;Uid=root;Pwd=fiap;";

        public MainWindow()
        {
            InitializeComponent();
        }

       
        private void BtnInserir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();
                    string query = "INSERT INTO Alunos (Nome, Idade) VALUES (@nome, @idade)";
                    MySqlCommand cmd = new MySqlCommand(query, conexao);

                    cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@idade", int.Parse(txtIdade.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Aluno cadastrado com sucesso!");
                    LimparCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir: " + ex.Message);
            }
        }

        private void BtnListar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(strConexao))
                {
                    string query = "SELECT * FROM Alunos";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conexao);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgAlunos.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao listar: " + ex.Message);
            }
        }

  
        private void BtnAtualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();
                    string query = "UPDATE Alunos SET Nome = @nome, Idade = @idade WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conexao);

                    cmd.Parameters.AddWithValue("@id", txtId.Text);
                    cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                    cmd.Parameters.AddWithValue("@idade", txtIdade.Text);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Dados do aluno atualizados!");
                    else
                        MessageBox.Show("ID não encontrado.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar: " + ex.Message);
            }
        }

      
        private void BtnRemover_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();
                    string query = "DELETE FROM Alunos WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conexao);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Aluno removido com sucesso!");
                    else
                        MessageBox.Show("Nenhum registro encontrado com este ID.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao remover: " + ex.Message);
            }
        }

       
        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (MySqlConnection conexao = new MySqlConnection(strConexao))
                {
                    conexao.Open();
                    string query = "SELECT Nome, Idade FROM Alunos WHERE Id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conexao);
                    cmd.Parameters.AddWithValue("@id", txtId.Text);

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtNome.Text = dr["Nome"].ToString();
                            txtIdade.Text = dr["Idade"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Registro não encontrado para o ID informado.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na busca: " + ex.Message);
            }
        }

        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtIdade.Clear();
        }
    }
}