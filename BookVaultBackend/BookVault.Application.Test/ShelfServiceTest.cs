using BookVault.Application.Services;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Exceptions;
using Moq;
using Xunit;
using System.Security.Cryptography.X509Certificates;
using BookVault.Domain.Entities;
using BookVault.Application.DTOs.Shelf.Requests;

namespace BookVault.Application.Test
{
    public class ShelfServiceTest
    {
        private readonly Mock<IShelfRepository> _shelfRepositoryMock;
        private readonly ShelfService _shelfService;

        public ShelfServiceTest()
        {
            _shelfRepositoryMock = new Mock<IShelfRepository>();
            _shelfService = new ShelfService(
                _shelfRepositoryMock.Object);
        }


        [Fact]
        public async Task GetAllAsync_ShouldreturnAllShelves()
        {
            // Arrange
            var shelves = new List<Shelf>
            {
                new Shelf { Id = 1, Shelvecode = 1, Capacity = 10 },
                new Shelf { Id = 2, Shelvecode = 2, Capacity = 20 }
            };
            _shelfRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(shelves);
            // Act
            var result = await _shelfService.GetAllAsync();
            // Assert
            Assert.Equal(2, result.Count());
        }


        [Fact]
        public async Task GetAllAsync_ShouldreturnEmptyList_WhenNoShelvesExist()
        {
            // Arrange
            _shelfRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<Shelf>());
            // Act
            var result = await _shelfService.GetAllAsync();
            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnShelfDetailsDto_WhenShelfExists()
        {
            //Arrange
            var shelfId = 1;
            var shelf = new Shelf
            {
                Id = shelfId,
                Shelvecode = 1,
                Capacity = 15,
            };

            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync(shelf);

            //Act 
            var result = await _shelfService.GetByIdAsync(shelfId);

            //Assert

            Assert.NotNull(result);
            Assert.Equal(shelf.Id, result.Id);
            Assert.Equal(shelf.Shelvecode, result.Shelvecode);
            Assert.Equal(shelf.Capacity, result.Capacity);


            //Verify
            _shelfRepositoryMock.Verify(
                repo => repo.GetByIdAsync(shelfId),
                Times.Once
                );

        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenShelfDoesNotExist()
        {
            //Arrange
            var shelfId = 1;
            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync((Shelf)null);
            //Act 
            var result = await _shelfService.GetByIdAsync(shelfId);
            //Assert
            Assert.Null(result);
            //Verify
            _shelfRepositoryMock.Verify(
                repo => repo.GetByIdAsync(shelfId),
                Times.Once
                );
        }


        //Create Async Shelf Test

        [Fact]
        public async Task CreateAsync_ShouldCreateShelf_WhenValidDataIsProvided()
        {
            // Arrange
            var dto = new CreateShelfDto
            {
                Shelvecode = 1,
                Capacity = 10,
            };
            _shelfRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(dto.Shelvecode))
                .ReturnsAsync((Shelf)null);

            //Act
            var result = await _shelfService.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);

            //Verify
            _shelfRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Shelf>()), Times.Once);
            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenShelfcodeAlreadyExists_ThrowsConflictException()
        {
            var createShelf = new CreateShelfDto
            {
                Shelvecode = 1,
                Capacity = 15
            };

            var existingShelf = new Shelf

            {
                Id = 1,
                Shelvecode = 1,
                Capacity = 20
            };

            _shelfRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(createShelf.Shelvecode))
                .ReturnsAsync(existingShelf);


            //Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _shelfService.CreateAsync(createShelf));

            // Verify
            _shelfRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Shelf>()),
                Times.Never

                );

            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        // We have no validation for this test that's why commented out 

        //[Fact]
        //public async Task CreateAsync_WhenShelfcodeIsEmpty_ThrowsBadRequestException()
        //{
        //    //Arrange
        //    var createShelf = new CreateShelfDto
        //    {
        //        // Shelfcode does not allowable NULL values that's why I gave 0 as value 
        //        Shelvecode = 0,
        //        Capacity = 15
        //    };


        //    // Acts & Assert
        //    await Assert.ThrowsAsync<BadRequestException>(() => _shelfService.CreateAsync(createShelf));

        //    //Verify

        //    _shelfRepositoryMock.Verify(
        //        repo => repo.AddAsync(It.IsAny<Shelf>()),
        //        Times.Never
        //        );

        //    _shelfRepositoryMock.Verify(
        //        repo => repo.SaveAsync(),

        //        Times.Never
        //        );
        //}


        //Update Async Shelf Test

        [Fact]
        public async Task UpdateAsync_WhenShelfDoesNotExist_ThrowsNotFoundException()
        {
            //Arrange
            var shelfId = 1;
            var updateShelfDto = new UpdateShelfDto
            {
                Shelvecode = shelfId,
                Capacity = 45
            };

            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync((Shelf)null);


            //Act & Assert

            await Assert.ThrowsAsync<NotFoundException>(() => _shelfService.UpdateAsync(shelfId, updateShelfDto));

            // Verify 

            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );

        }


        // We have no this validation, but I created just for anycase

        //[Fact]
        //public async Task UpdateAsync_WhenShelfExists_ThrowsSuccesExpectation()
        //    {

        //    //Arrange
        //    var shelfId = 1;
        //    var existingShelf = new Shelf
        //    {
        //        Id = shelfId,
        //        Shelvecode = 5,
        //        Capacity = 75
        //    };

        //    var updateShelfDto = new UpdateShelfDto
        //    {
        //        Shelvecode = 10,
        //        Capacity = 100
        //    };

        //    _shelfRepositoryMock
        //        .Setup(repo => repo.GetByIdAsync(shelfId))
        //        .ReturnsAsync(existingShelf);

        //    //Act&Asserts

        //    await _shelfService.UpdateAsync(shelfId, updateShelfDto);


        //    Assert.Equal(10, existingShelf.Shelvecode);
        //    Assert.Equal(100, existingShelf.Shelvecode);

        //    // Verify


        //    _shelfRepositoryMock.Verify(
        //        repo => repo.SaveAsync(),
        //        Times.Once
        //        );
        //    }


        [Fact]
        public async Task UpdateAsync_WhenShelfCodeAlreadyExists_ThrowsConflictException()
        {
            var shelfId = 1;

            var existingShelf = new Shelf
            {
                Id = shelfId,
                Shelvecode = 11,
                Capacity = 15
            };

            var matchedShelf = new Shelf
            {
                Id = 2,
                Shelvecode = 17,
                Capacity = 30
            };

            var updateShelfDto = new UpdateShelfDto
            {

                Shelvecode = 17,
                Capacity = 15
            };

            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync(existingShelf);

            _shelfRepositoryMock
                .Setup(repo => repo.GetByCodeAsync(updateShelfDto.Shelvecode))
                .ReturnsAsync(matchedShelf);

            // Act & Asset
            await Assert.ThrowsAsync<ConflictException>(
                () => _shelfService.UpdateAsync(shelfId, updateShelfDto));


            // Verify
            _shelfRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<Shelf>()),
                Times.Never);

            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never);
        }

        //Delete Async Shelf Test

        [Fact]
        public async Task DeleteAsync_WhenShelfDoesNotExist_ThrowsNotFoundException()
        {
            //Arrange
            var shelfId = 1;
            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync((Shelf)null);
            //Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _shelfService.DeleteAsync(shelfId));
            // Verify
            _shelfRepositoryMock.Verify(
                repo => repo.Delete(It.IsAny<Shelf>()),
                Times.Never);
            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WhenShelfExists_DeletesShelf()
        {
            //Arrange
            var shelfId = 1;
            var existingShelf = new Shelf
            {
                Id = shelfId,
                Shelvecode = 5,
                Capacity = 75
            };
            _shelfRepositoryMock
                .Setup(repo => repo.GetByIdAsync(shelfId))
                .ReturnsAsync(existingShelf);
            //Act
            await _shelfService.DeleteAsync(shelfId);
            // Verify
            _shelfRepositoryMock.Verify(
                repo => repo.Delete(existingShelf),
                Times.Once);
            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Once);
        }

        [Fact]

        public async Task DeleteAsync_WhenShelfContainsBooks_ThrowsConflictExpectation()
        {
            var shelfId = 1;
            var authorId = Guid.NewGuid();
            var existingShelf = new Shelf
            {
                Id= shelfId,
                Capacity = 17,
                Books = new List<Book>
                {
                    new Book
                    {
                    Id = Guid.NewGuid(),
                    Title = "Sample Book",
                    Authorid = authorId,
                    Publisherid = Guid.NewGuid(),
                    Createdat = DateTime.UtcNow,
                    Updatedat = DateTime.UtcNow
                    }
                }
            };

            _shelfRepositoryMock
                   .Setup(repo => repo.GetByIdAsync(shelfId))
                   .ReturnsAsync(existingShelf);
            //Acts & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _shelfService.DeleteAsync(shelfId));
            //Verify

            _shelfRepositoryMock.Verify(
                repo => repo.Delete(It.IsAny<Shelf>()),
                Times.Never
                );

            _shelfRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );

        }

        
    }
}
