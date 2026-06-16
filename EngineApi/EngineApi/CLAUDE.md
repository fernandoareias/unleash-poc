# Feature Toggle por Annotation no Motor de Regras

## Contexto e problema

O motor de regras possui centenas de implementações de regras (strategies). Surgiu a necessidade de habilitar e desabilitar cada regra individualmente em tempo de execução, através do Unleash, sem recorrer a condicionais hardcoded em C# espalhadas pelo código. O objetivo era ter uma forma declarativa de marcar cada regra com sua respectiva feature flag, mantendo as classes de regra limpas e focadas apenas na sua lógica de negócio.

## Solução adotada

A solução utiliza um atributo customizado (`FeatureFlagAttribute`) que é aplicado diretamente na classe de cada regra. Esse atributo carrega o nome da flag no Unleash e um valor padrão a ser assumido quando a flag não puder ser resolvida. A consulta ao Unleash foi colocada dentro do próprio atributo, exposta através de uma propriedade `IsEnabled`, de modo que o motor de regras não precise conhecer ou referenciar o Unleash diretamente — ele apenas lê essa propriedade e decide se executa ou ignora a regra.

## Componentes

**Acessor estático (`FeatureToggle`)** — Como um atributo em C# é instanciado pelo CLR e não pelo container de injeção de dependência, ele não pode receber o `IUnleash` pelo construtor. Para contornar isso, foi criado um ponto de acesso estático que é configurado uma única vez na inicialização da aplicação, logo após a construção do provider de serviços. Esse acessor encapsula a chamada ao Unleash e retorna o valor padrão caso ainda não tenha sido configurado, evitando falhas de referência nula.

**Atributo (`FeatureFlagAttribute`)** — Aplicável a classes, recebe o nome da flag e o comportamento padrão. Expõe a propriedade `IsEnabled`, que internamente consulta o Unleash através do acessor estático. É esse atributo que concentra toda a lógica de verificação da flag.

**Motor de regras (`RuleEngine`)** — Ao percorrer as regras, lê o atributo de cada uma e consulta apenas a propriedade `IsEnabled`. Se a regra não possui o atributo, ela é executada normalmente. Se possui o atributo e a flag está desabilitada, a regra é simplesmente ignorada. O motor não tem nenhuma referência ao Unleash.

## Decisões técnicas relevantes

A leitura do atributo via reflexão é cacheada por tipo dentro do motor de regras, garantindo que a operação de reflexão (custosa) ocorra apenas uma vez por classe e não a cada execução. Já a consulta ao Unleash através do `IsEnabled` deliberadamente não é cacheada, pois precisa refletir o estado atual da flag a cada execução — isso permite que uma regra seja desligada em tempo real. Como o Unleash mantém o estado das flags em memória e o atualiza em segundo plano, essa consulta frequente tem custo baixo.

A ordem de inicialização é importante: a configuração do acessor estático precisa ocorrer antes da primeira avaliação de regras. Enquanto isso não acontece, o sistema assume o valor padrão definido em cada atributo, sem gerar erros.

## Limitação conhecida

O desenho atende ao cenário de liga/desliga global das regras. Não contempla avaliação de flags por contexto (como habilitar uma regra apenas para determinado tenant ou usuário via `UnleashContext`), pois o atributo não tem acesso ao contexto da requisição. Caso essa necessidade surja, seria preciso repassar o contexto para a verificação, o que alteraria o modelo atual em que o motor apenas lê uma propriedade.