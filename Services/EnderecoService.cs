

    // O serviço é responsável por implementar a lógica de negócios da aplicação, ou seja, ele contém os métodos que realizam as operações necessárias para atender às requisições do cliente.
    // Ele atua como uma camada intermediária entre o controlador e o acesso aos dados, garantindo que a lógica de negócios seja separada da lógica de apresentação e da lógica de acesso aos dados.
    // O serviço é onde você implementa as regras de negócio, validações e outras operações relacionadas à manipulação dos dados.

    // O context é a classe que representa a conexão com o banco de dados e é usada para realizar operações de leitura e escrita no banco.
    // Ele é responsável por gerenciar as entidades

    // 1- Criar um metodo construtor
    // 2- Criar um metodo para cada operação (CRUD)
    using apiAutenticacao.Data;
    using apiAutenticacao.Models;
    using apiAutenticacao.Models.DTO;
    using Microsoft.EntityFrameworkCore;

    namespace apiAutenticacao.Services
    {
        public class EnderecoService
        {
            private readonly AppDbContext _context;

            public EnderecoService(AppDbContext context)
            {

                _context = context;

            }


            public async Task<List<Endereco>> GetEnderecosAsync()
            {

                return await _context.Endereco.ToListAsync();

            }

            public async Task<bool> CreateAddressAsync(CadastroEnderecoDTO endereco)
            {


                Endereco enderecoGravar = new Endereco
                {
                    Logradouro = endereco.Logradouro,
                    Numero = endereco.Numero,
                    Complemento = endereco.Complemento,
                    Bairro = endereco.Bairro,
                    Cidade = endereco.Cidade,
                    Estado = endereco.Estado,
                    Cep = endereco.Cep,
                    UsuarioId = endereco.UsuarioId  
                };


                _context.Endereco.Add(enderecoGravar);
                int result = await _context.SaveChangesAsync();

                return result > 0;

            }



        }
    }