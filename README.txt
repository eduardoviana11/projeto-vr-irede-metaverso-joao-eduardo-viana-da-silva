Projeto Final: Escritório Virtual - Projeto Básico
Autor: João Eduardo Viana da Silva
Trilha: 1


1. Descrição do Projeto
Este projeto consiste em um "Escritório Virtual", estruturado para oferecer uma experiência imersiva e profissional em Realidade Virtual. O ambiente simula um espaço de Co-working contendo áreas de estações de trabalho (cubículos), sala de reuniões e um lounge de descanso.


2. Configuração Técnica
Motor Gráfico: Unity 6.3 6000.3.13f1

SDK Utilizado: Meta XR SDK

Plataforma Alvo: Android (Meta Quest)

Gerenciamento: XR Plugin Management configurado e ativo.


3. Instruções de Navegação
Para testar o cenário e caminhar pelo escritório no Unity Editor:

W, A, S, D: Movimentação pelo cenário.

Mouse: Rotação da visão / câmera.


4. Dificuldades no desenvolvimento
Durante o desenvolvimento do projeto, enfrentei alguns problemas, destacando-se dois pontos principais:

Alinhamento de objetos: O posicionamento das paredes ao redor das janelas foi difícil para alinhar perfeitamente. Como solução, utilizei blocos menores contornando as janelas.

Instabilidade do Simulador: Os testes com o MetaXRSimulator causaram diversos bugs e ocasionaram rollbacks inesperados no projeto. Para contornar essa limitação, passei a salvar o projeto a cada progresso significativo.