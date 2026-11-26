using BookVault.Application.Services;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Exceptions;
using Moq;
using Xunit;
using System.Security.Cryptography.X509Certificates;
using BookVault.Domain.Entities;
using BookVault.Application.DTOs.Room.Requests;

namespace BookVault.Application.Test
{
    public class RoomSeviceTest
    {
        private readonly Mock<IRoomRepository> _roomRepositoryMock;

        private readonly RoomService _roomService;

        public RoomSeviceTest()
        {
            _roomRepositoryMock = new Mock<IRoomRepository>();
            _roomService = new RoomService(
                _roomRepositoryMock.Object

                );
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnRoomList()
        {
            //Arrange 
            var rooms = new List<Room>
            {
                new Room
                {
                    Id = 1,

                },
                new Room
                {
                    Id =2,
                }
            };

            _roomRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(rooms);

            //Act 
            var result = await _roomService.GetAllAsync();

            //Assert
            Assert.NotEmpty(result);
            Assert.Equal(2, result.Count());

            //Verify 

            _roomRepositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once);
        }


        [Fact]
        public async Task GetAllAsync_WhenListIsEmpty()
        {
            _roomRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<Room>());


            var result = await _roomService.GetAllAsync();

            //Asset
            Assert.NotNull(result);
            Assert.Empty(result);

            //Verify
            _roomRepositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once
                );
        }


        [Fact]
        public async Task GetByIdAsync_ShouldRetrunRoomDetails_WhenRoomExists()
        {
            //Arrange
            var roomId = 1;
            var room = new Room
            {
                Id = roomId,
            };

            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync(room);

            //Act
            var result = await _roomService.GetByIdAsync(roomId);

            //Assert 
            Assert.NotNull(result);
            Assert.Equal(room.Id, result.Id);

            //Verify
            _roomRepositoryMock.Verify(
                repo => repo.GetByIdAsync(roomId),
                Times.Once
                );
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnEmptyResult_WhenRommDoesNotExist()
        {
            //Arrange
            var roomId = 1;
            var room = new Room
            {
                Id = roomId
            };

            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync((Room?)null);
            // Act 
            var result = await _roomService.GetByIdAsync(roomId);

            //Assert
            Assert.Null(result);

          
        }

        // Create Async Tests

        [Fact]
        public async Task CreateAsync_WhenTitleIsEmptyOrNull_ThrowsBadRequestException()
        {
            var createRoomDto = new CreateRoomDto
            {
                Title = "",
                Roomnumber = 35,
                Capacity = 150,
                Roomfloor = 3,
                Description = "Tome text"
            };

            // Act And Assert

            await Assert.ThrowsAsync<BadRequestException>(() => _roomService.CreateAsync(createRoomDto));

            _roomRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Room>()),
                Times.Never
                );

            _roomRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        [Fact]
        public async Task CreateAsync_WhenRoomNumberAlresdyExists_ThrowsConflictException()
        {
            //Arrange
            var createRoomDto = new CreateRoomDto
            {
                Title = "Title",
                Roomnumber = 11,
                Roomfloor = 1,
                Capacity = 165,
                Description = "Some Text"
            };

            var existingRomm = new Room
            {
                Id = 15,
                Title = createRoomDto.Title,
                Roomnumber = createRoomDto.Roomnumber,
                Roomfloor = createRoomDto.Roomfloor,
                Capacity = createRoomDto.Capacity,
                Description = createRoomDto.Description
            };

            _roomRepositoryMock
                .Setup(repo => repo.GetByRoomNumberAsync(createRoomDto.Roomnumber))
                .ReturnsAsync(existingRomm);

            //Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _roomService.CreateAsync(createRoomDto));

            //Verify
            _roomRepositoryMock.Verify(
                repo =>repo.AddAsync(It.IsAny<Room>()),
                Times.Never
                );

            _roomRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        //Update Async Tests

        [Fact]
        public async Task UpdateAsync_WhenRommNotFound_ThrowsNotFoundException()
        {
            //Arrange
            var roomId = 1;

            var updateRoomDto = new UpdateRoomDto
            {
                Title = "New Title",
                Roomnumber = 10,
                Capacity = 100,
                Description = "Some text"
            };

            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync((Room)null);
            //Act 

            await Assert.ThrowsAsync<NotFoundException>(() => _roomService.UpdateAsync(roomId, updateRoomDto));

            //Verify
            _roomRepositoryMock.Verify(
                repo =>repo.GetByIdAsync(roomId),
                Times.Once
                );
        }

        [Fact]
        public async Task UpdateAsync_WhenTitleIsRequired_ThrowsBadRequestException()
        {
            //Arrange

            var roomId = 1;

            var existingRoom = new Room
            {
                Id = roomId,
                Title = "Title",
                Capacity = 156,
                Roomfloor = 1,
                Roomnumber = 157,
                Description = "Some text"
            };
            var updateRoomDto = new UpdateRoomDto
            {
                
                Title = " ",
                Capacity = 152,
                Roomnumber = 1,
                Description = "Some text"

            };

            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync(existingRoom);

            //Act&Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _roomService.UpdateAsync(roomId, updateRoomDto));

            //Verify
            _roomRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<Room>()),
                Times.Never
            );

            _roomRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        // Delete Async Tests

        [Fact]
        public async Task DeleteAsync_WhenRoomNotFound_ThrowsNotFoundException()
        {
            // Arrange
            var roomId = 1;

            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync((Room)null);

            //Act and Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _roomService.DeleteAsync(roomId));

            //Verify
            _roomRepositoryMock.Verify(
                repo => repo.Delete(It.IsAny<Room>()),
                Times.Never
                );

            _roomRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );


        }

        [Fact]
        public async Task DeleteAsync_WhenRoomContainsSections_ThrowsConflictException()
        {
            //Arrange 
            var roomId = 1;
            var existingRoom = new Room
            {
                Id = roomId,
                Sections = new List<Section>
                {
                 new Section
                {
                    Id = 1,
                }
                }
            };


            _roomRepositoryMock
                .Setup(repo => repo.GetByIdAsync(roomId))
                .ReturnsAsync(existingRoom);

            //Act&Assert
            await Assert.ThrowsAsync<ConflictException>(() => _roomService.DeleteAsync(roomId));

            //Verify

            _roomRepositoryMock.Verify(
                repo =>repo.Delete(It.IsAny<Room>()),
                Times.Never
                );

            _roomRepositoryMock.Verify(
                repo =>repo.SaveAsync(),
                Times.Never
                );
        
        }

    }
}
