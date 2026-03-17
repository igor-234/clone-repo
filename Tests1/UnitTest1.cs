using ConsoleApp3;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Moq;

namespace Tests1
{
    public class CrmFacadeTest()
    {
        [Fact]
        public void RegisterNewClientWithFirstOrder_ShuldCall_AddClientAndAddOrder()
        {
            // ---Arange(Подготовка)---
            //1. Делаем mock-объекты для зависимостей
            var mockClientWriter = new Mock<IClientWriter>();
            var mockOrderWriter = new Mock<IOrderWriter>();

            mockClientWriter.Setup(w => w.AddClient(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(new Client(1, "Test", "Test@mail.ru", DateTime.Now));

            var facade = new CrmFacade(mockClientWriter.Object, mockOrderWriter.Object);

            //2. Вызов ключевого действия
            facade.RegisterNewClientWithFirstOrder("Иван", "Ivan@mail.ru", "Заказ_1", 100);

            //3. Сравниваем фактический результат с ожидаемым
            // Проверяем, что метод AddClient был вызван только 1 раз
            mockClientWriter.Verify(w => w.AddClient(It.IsAny<string>(), It.IsAny<string>()), Times.Once());

            //Проверяем, что метод AddOrderForClient был вызван 1 раз
            mockOrderWriter.Verify(w => w.AddOrderForClient(It.IsAny<int>(),It.IsAny<string>(), It.IsAny<decimal>()), Times.Once());
        }
    }
}
