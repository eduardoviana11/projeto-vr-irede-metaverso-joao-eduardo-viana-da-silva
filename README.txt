Projeto Final: Escritório Virtual - Projeto Avançado
Autor: João Eduardo Viana da Silva
Trilha: 1


1. Descrição do Projeto
Este projeto consiste em um "Escritório Virtual", estruturado para oferecer uma experiência imersiva e profissional em Realidade Virtual. O ambiente simula um espaço de Co-working contendo áreas de estações de trabalho (cubículos), sala de reuniões e um lounge de descanso. Nessa etapa, o projeto recebeu também scripts em C# para interações com o ambiente.


2. Configuração Técnica
Motor Gráfico: Unity 6.3 6000.3.13f1

SDK Utilizado: Meta XR SDK

Plataforma Alvo: Android (Meta Quest)

Gerenciamento: XR Plugin Management configurado e ativo.

Lógica: Scripts desenvolvidos em C# para controle de física (Colliders/Triggers) e Raycast.


3. Funcionalidades Implementadas
Iluminação Física (Triggers): Interruptores configurados com colisores espaciais. Ao tocar no interruptor físico com a mão virtual, o script alterna o estado dos Point Lights da sala.

Portas Automáticas (Proximidade): Utilização de Triggers de área combinados com a função matemática Quaternion.Slerp, garantindo que as portas girem suavemente em suas dobradiças ao detectar a aproximação do usuário.

Quadro de Tarefas Interativo (Raycast): Uso de sistema de apontamento e clique via Raycast. O usuário aponta o controle para o quadro de cortiça na sala de reuniões e dispara a chamada de sistema Application.OpenURL, abrindo diretamente o Trello no navegador do Meta Quest.


4. Instruções de Navegação
Para testar o cenário e caminhar pelo escritório no Unity Editor:

W, A, S, D: Movimentação pelo cenário.

Mouse: Rotação da visão / câmera.

Clique Esquerdo do Mouse: Dispara o raio de interação (Raycast) para acionar objetos à distância, como o quadro do Trello.


5. Dificuldades e pontos importantes no desenvolvimento
Durante o desenvolvimento do projeto, enfrentei alguns problemas, destacando-se dois pontos principais:

Alinhamento de objetos: O posicionamento das paredes ao redor das janelas foi difícil para alinhar perfeitamente. Como solução, utilizei blocos menores contornando as janelas.

Instabilidade do Simulador: Os testes com o MetaXRSimulator causaram diversos bugs e ocasionaram rollbacks inesperados no projeto. Para contornar essa limitação, passei a salvar o projeto a cada progresso significativo.

Criação dos scripts: A criação dos scripts foi mais fácil do que pensei, já que toda a integração do código em C# com o Unity é bem simplificada, tornando o desenvolvimento muito fluido.


