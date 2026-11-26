using BookVault.Application.Services;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Exceptions;
using Moq;
using Xunit;
using System.Security.Cryptography.X509Certificates;
using BookVault.Domain.Entities;
using BookVault.Application.DTOs.BookCase.Requests;

namespace BookVault.Application.Test
{
    public class BookCaseServiceTest
    {
        private readonly Mock<IBookCaseRepository> _bookCaseRepositoryMock;

        private readonly BookCaseService _bookCaseService;

        public BookCaseServiceTest()
        {
            _bookCaseRepositoryMock = new Mock<IBookCaseRepository>();
            _bookCaseService = new BookCaseService(
                _bookCaseRepositoryMock.Object
                );
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnListOfBookCases()
        {
            var bookCases = new List<BookCase>
            {
                new BookCase
                {
                    Id = 1,
                    Casenumber = 12
                },
                new BookCase
                {
                    Id =2,
                    Casenumber =33
                }
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(bookCases);

            //Act 
            var result = await _bookCaseService.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(bookCases.Count, result.Count());
        }

        [Fact]
        public async Task GetAllAsync_WhenCaselistIsEmpty()
        {
            //Arrange 
            _bookCaseRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<BookCase>());

            //Act 
            var result = await _bookCaseService.GetAllAsync();

            //Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            //Verify
            _bookCaseRepositoryMock.Verify(
                repo => repo.GetAllAsync(),
                Times.Once
                );
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCaseDetails()
        {
            //Arrange
            var bookCaseId = 1;
            var bookCase = new BookCase
            {
                Id = bookCaseId
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync(bookCase);

            //Act
            var result = await _bookCaseService.GetByIdAsync(bookCaseId);

            //Assert
            Assert.NotNull(result);
            Assert.Equal(bookCase.Id, result.Id);


            //Verify
            _bookCaseRepositoryMock.Verify(
                repo => repo.GetByIdAsync(bookCaseId),

                Times.Once
                );
        }


        [Fact]
        public async Task GetByIdAsync_ThrowsNotFoundException_WhenCaseNotExists()
        {

            //Arrange
            var bookCaseId = 1;

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync((BookCase)null);

            //Act
            var result = await _bookCaseService.GetByIdAsync(bookCaseId);

            //&Assert
            Assert.Null(result);

            //Verify
            _bookCaseRepositoryMock.Verify(
                repo => repo.GetByIdAsync(bookCaseId),
                Times.Once

                );

        }

        // Create Async Tests

        [Fact]
        public async Task CreateAsync_ShouldCaseNumberMoreThanZero_BadRequestException()
        {
            //Arrange
            var createBookCaseDto = new CreateBookCaseDto
            {
                Casenumber = 0,
                Capacity = 130
            };


            // Act&Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _bookCaseService.CreateAsync(createBookCaseDto));

            //Verify

            _bookCaseRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<BookCase>()),
                Times.Never
                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.GetByCaseNumberAsync(createBookCaseDto.Casenumber),
                Times.Never
                );



            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );

        }


        [Fact]
        public async Task CreateAsync_CapacityCannotBeNegative_ThrowsBadRequestException()
        {
            //Arrange
            var createBookCaseDto = new CreateBookCaseDto
            {
                Casenumber = 2,
                Capacity = -65
            };

            //Assert

            await Assert.ThrowsAsync<BadRequestException>(() => _bookCaseService.CreateAsync(createBookCaseDto));

            //Verify

            _bookCaseRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<BookCase>()),
                Times.Never
                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never

                );
        }


        [Fact]
        public async Task CreateAsync_WhenCaseNumberAlreadyExist_ThrowsConflictException()
        {
            //Arrange
            var createBookCaseDto = new CreateBookCaseDto
            {
                Casenumber = 3,
                Capacity = 32
            };

            var existingBookCase = new BookCase
            {
                Casenumber = 3,
                Capacity = 73
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByCaseNumberAsync(createBookCaseDto.Casenumber))
                .ReturnsAsync(existingBookCase);

            //Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _bookCaseService.CreateAsync(createBookCaseDto));

            //Verify 

            _bookCaseRepositoryMock.Verify(
                repo =>  repo.AddAsync(It.IsAny<BookCase>()),
                Times.Never
                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
               
        }

        // Update Async Tests

        [Fact]
        public async Task UpdateAsync_WhenBookCaseNotFound_ThrowsNotFoundException()
        {
            var bookCaseId = 4;

            var updateBookCaseDto = new UpdateBookCaseDto
            {
                Casenumber = 7,
                Capacity = 33
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync((BookCase)null);

            //Act & Assert

            await Assert.ThrowsAsync<NotFoundException>(() => _bookCaseService.UpdateAsync(bookCaseId, updateBookCaseDto));

            //Verify

            _bookCaseRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<BookCase>()),
                Times.Never
                
                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        [Fact]
        public async Task UpdateAsync_WhenCaseNumberIsNegative_ThrowsBadRequestException()
        {
            //Arrange
            var bookCaseId = 33;

            var existingBookCaseDto = new BookCase
            {
                Casenumber = 7,
                Capacity = 75
            };

            var updateBookCaseDto = new UpdateBookCaseDto
            {
                Casenumber = -7,
                Capacity = 75
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync(existingBookCaseDto);

            //Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _bookCaseService.UpdateAsync(bookCaseId, updateBookCaseDto));

            //Verify

            _bookCaseRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<BookCase>()),
                Times.Never

                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }


        [Fact]
        public async Task UpdateAsync_WhenCapacityIsNegative_ThrowsBadRequestException()
        {
            //Arrange
            var bookCaseId = 33;

            var existingBookCaseDto = new BookCase
            {
                Casenumber = 7,
                Capacity = 75
            };

            var updateBookCaseDto = new UpdateBookCaseDto
            {
                Casenumber = 7,
                Capacity = -75
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync(existingBookCaseDto);

            //Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(() => _bookCaseService.UpdateAsync(bookCaseId, updateBookCaseDto));

            //Verify

            _bookCaseRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<BookCase>()),
                Times.Never

                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        [Fact]
        public async Task UpdateAsync_WhenCaseAlreadyExists_ThrowsConflictException()
        {
            var bookCaseId = 2;

            var existiingBooCaseDto = new BookCase
            {
                Id = bookCaseId,
                Casenumber = 3,
                Capacity = 21
            };

            var updateBookCaseDto = new UpdateBookCaseDto
            {
                Casenumber = 5,
                Capacity = 21
            };

            var matchedBookCaseDto = new BookCase
            {
                Id = 5,
                Casenumber = 5,
                Capacity = 40
            };

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync(existiingBooCaseDto);

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByCaseNumberAsync(updateBookCaseDto.Casenumber))
                .ReturnsAsync(matchedBookCaseDto);

            // Act& Assert

            await Assert.ThrowsAsync<ConflictException>(() => _bookCaseService.UpdateAsync(bookCaseId, updateBookCaseDto));


            //Verify
            _bookCaseRepositoryMock.Verify(
                repo => repo.Update(It.IsAny<BookCase>()),
                Times.Never
                );

            _bookCaseRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never
                );
        }

        //Delete Async Test

        [Fact]
        public async Task DeleteAsync_WhenBookCaseIsNotExist_ThrowsNotFoundException()
        {
            //Arrange
            var bookCaseId = 1;

            _bookCaseRepositoryMock
                .Setup(repo => repo.GetByIdAsync(bookCaseId))
                .ReturnsAsync((BookCase)null);

            //Act&Assert

            await Assert.ThrowsAsync<NotFoundException>(() => _bookCaseService.DeleteAsync(bookCaseId));

            //Verify
            _bookCaseRepositoryMock.Verify(
                repo => repo.Delete(It.IsAny<BookCase>()),
                Times.Never
                );

            _bookCaseRepositoryMock.Verify(
                repo =>repo.SaveAsync(),
                Times.Never
                
                );
        }
    }
}
