//1.Peça ao usuário para digitar seu nome, idade, cidade área da Programação que mais gosta e hobbies.
string nome;
int idade;
string cidade;
string areaProgramacao;
string hobbies;


Console.WriteLine("Digite seu nome:");
nome = Console.ReadLine();

Console.WriteLine("Digite sua idade:");
idade = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite sua cidade:");
cidade = Console.ReadLine();

Console.WriteLine("Digite a área da Programação que mais gosta:");
areaProgramacao = Console.ReadLine();

Console.WriteLine("Digite seus hobbies:");
hobbies = Console.ReadLine();

Console.WriteLine($"Seu nome é {nome}, você tem {idade} anos, você mora em {cidade}, sua área de programação favorita é a {areaProgramacao} e seus hobbies são {hobbies}");



//2. Peça ao usuário para digitar uma letra. Converta para char e mostre a mensagem: Você digitou a letra: X
char letra;

Console.WriteLine("Digite uma letra:");
letra = Convert.ToChar(Console.ReadLine());

Console.WriteLine($"Você digitou a letra: {letra}");



//3. Soma de Dois Números Leia dois números inteiros e mostre a soma deles.
int numero1, numero2, soma;

Console.WriteLine("Digite o primeiro número:");
numero1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
numero2 = Convert.ToInt16(Console.ReadLine());

soma = numero1 + numero2;

Console.WriteLine($"A soma dos dois números é: {soma}");