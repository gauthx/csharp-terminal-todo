using Todo;
using Todo.repositories;

var inMemoryTodo = new InMemoryTodo();
var todoApplication = new TodoApplication(inMemoryTodo);
todoApplication.Run();