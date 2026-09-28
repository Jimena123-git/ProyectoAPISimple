Patrón Factory

El patrón Factory resuelve el problema de la creación de objetos sin especificar la clase exacta del objeto que se va a crear. Es conveniente usarlo en situaciones donde se necesita crear objetos de diferentes tipos pero se desea mantener el código más flexible y desacoplado. Por ejemplo, en un sistema de alarmas se puede usar para crear distintos tipos de alarmas sin tener que modificar el código que las utiliza.

Por ejemplo, en una aplicación de gestión de vehículos, donde se pueden crear diferentes tipos de vehículos (como coches, motos y camiones) a través de una fábrica que decide qué clase instanciar según los parámetros proporcionados.

Patrón Observer

El patrón Observer es un patrón de diseño de software que define una relación de dependencia uno a muchos entre objetos, de manera que cuando un objeto cambia su estado, todos sus dependientes se notifican y actualizan su comportamiento en consecuencia. El propósito del patrón Observer en una aplicación es permitir que los objetos se comuniquen entre sí de manera eficiente y desacoplada.
Por ejemplo de uso del patrón Observer en una aplicación de redes sociales, donde los usuarios pueden seguir a otros usuarios. Cuando un usuario publica una nueva actualización, todos sus seguidores (observadores) son notificados automáticamente y pueden ver la nueva publicación en su feed sin necesidad de consultar manualmente al usuario que publicó la actualización. Esto permite una comunicación eficiente y mantiene a los usuarios informados sobre las actividades de aquellos a quienes siguen.


