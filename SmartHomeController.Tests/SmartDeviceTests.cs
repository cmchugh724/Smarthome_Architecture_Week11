namespace SmartHomeController.Tests
{
    public class SmartDeviceTests
    {
        [Fact]
        public void Constructor_SetsIDAndStatus() {

            //Arrange and Act

            SmartDevice device = new SmartDevice(7, "Hall lamp", true);

            //Assert

            Assert.Equal(7, device.DeviceID);
            Assert.Equal("Hall lamp", device.DeviceName);
            Assert.True(device.Status);

        }

        [Fact]

        public void TurnOn_TurnOff_SetStatusToTrue()
        {

            //arrange
            SmartDevice device = new SmartDevice(1, "Lamp", false);

            //act
            device.TurnOn();
            //Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]

        public void TurnOn_fromEitherState_EndsOn(bool value)
        {
            //arrange
            SmartDevice device = new SmartDevice(1, "Lamp", value);
            //act
            device.TurnOn();
            //Assert
            Assert.True(device.Status);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(int.MinValue)]

        public void Constructor_IDBelowMinValue_Throw(int id)
        {
            Assert.Throws<ArgumentException>(() => new SmartDevice(id, "lamp", true));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(30)]

        public void Constructir_NameLengthOutOfRange_Throws(int length)
        {
            //Arrange and Act
            string name = new string ('a', length);

            //assert
            Assert.Throws<ArgumentException>(() => new SmartDevice(1, name, true));
        }



    }
}
