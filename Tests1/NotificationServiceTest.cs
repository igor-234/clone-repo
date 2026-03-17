using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using SystemSRV;

namespace Tests1
{
    public class NotificationServiceTest()
    {
        [Fact]
        public void NotifyUser_ShouldSendMessage_WhenUserFinded()
        {
            // ---Arange(Подготовка)---
            //1. Делаем mock-объекты для зависимостей
            var mockUserRepo = new Mock<IUserRepo>();
            var mockMessageSender = new Mock<IMessageSender>();

            mockUserRepo.Setup(u => u.GetUserById(It.IsAny<int>())).Returns(new User(1, "Тест", "Test@mail.ru"));

            var notification = new NotificationService(mockUserRepo.Object, mockMessageSender.Object);

            //2. Вызов ключевого действия
            notification.NotifyUser(1, "Message");

            //3. Сравниваем фактический результат с ожидаемым
            //Проверяем, что метод GetUserById был вызван 1 раз
            mockUserRepo.Verify(u => u.GetUserById(It.IsAny<int>()), Times.Once());
            //Проверяем, что метод SendMessage был вызван 1 раз
            mockMessageSender.Verify(m => m.SendMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
        }

        [Fact]
        public void NotifyUser_ShouldSendMessage_WhenUserNotFinded()
        {
            // ---Arange(Подготовка)---
            //1. Делаем mock-объекты для зависимостей
            var mockUserRepo = new Mock<IUserRepo>();
            var mockMessageSender = new Mock<IMessageSender>();

            mockUserRepo.Setup(u => u.GetUserById(It.IsAny<int>())).Returns((User)null);

            var notification = new NotificationService(mockUserRepo.Object, mockMessageSender.Object);
            Assert.Throws<ArgumentException>(() => notification.NotifyUser(2, "Тест"));

            mockMessageSender.Verify(m => m.SendMessage(It.IsAny<string>(), It.IsAny<string>()), Times.Never());
        }
    }
}
