using BookVault.Application.Services;
using BookVault.Application.Interfaces.Repositories;
using BookVault.Application.Exceptions;
using Moq;
using Xunit;
using System.Security.Cryptography.X509Certificates;
using BookVault.Domain.Entities;
using BookVault.Application.DTOs.Section.Requests;

namespace BookVault.Application.Test
{
    public class SectionServiceTest
    {
        private readonly Mock<ISectionRepository> _sectionRepositoryMock;
        private readonly SectionService _sectionService;

        public SectionServiceTest()
        {
            _sectionRepositoryMock = new Mock<ISectionRepository>();
            _sectionService = new SectionService(
                _sectionRepositoryMock.Object
                );
        }

        [Fact]
        public async Task GetAllAsync_WhenListIsEmpty_ReturnsEmptyList()
        {
            // Arrange
            _sectionRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<Section>());
            // Act
            var result = await _sectionService.GetAllAsync();
            // Assert
            Assert.Empty(result);
        }


        [Fact]
        public async Task GetAllAsync_WhenListIsNotEmpty_ReturnsListOfSectionDtos()
        {
            // Arrange
            var sections = new List<Section>
            {
                new Section { Id = 1, Title = "Section 1" },
                new Section { Id = 2, Title = "Section 2" }
            };

            _sectionRepositoryMock
                .Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(sections);

            // Act
            var result = await _sectionService.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, dto => dto.Id == 1 && dto.Title == "Section 1");
            Assert.Contains(result, dto => dto.Id == 2 && dto.Title == "Section 2");
        }


        [Fact]
        public async Task GetByIdAsync_WhenSectionExists_ReturnsSectionDetailsDto()
        {
            // Arrange
            var section = new Section { Id = 1, Title = "Section 1" };
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(section);
            // Act
            var result = await _sectionService.GetByIdAsync(1);
            // Assert
            Assert.Equal(1, result.Id);
            Assert.Equal("Section 1", result.Title);
        }

        [Fact]
        public async Task GetByIdAsync_WhenSectionDoesNotExist_ThrowsNotFoundException()
        {
            // Arrange
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync((Section)null);
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _sectionService.GetByIdAsync(1)
            );
        }


        //Create Async Tests

        [Fact]

        public async Task CreateAsync_WhenSectionCreatedSuccessfully_ReturnsSectionId()
        {
            // Arrange
            var dto = new CreateSectionDto
            {
                Title = "New Section",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "A new section",
                Roomid = 1
            };

            _sectionRepositoryMock
                .Setup(repo => repo.GetByTitleAsync(dto.Title))
                .ReturnsAsync((Section)null);

            _sectionRepositoryMock
                .Setup(repo => repo.AddAsync(It.IsAny<Section>()))
                .Callback<Section>(section => section.Id = 1)
                .Returns(Task.CompletedTask);

            _sectionRepositoryMock
                .Setup(repo => repo.SaveAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _sectionService.CreateAsync(dto);

            // Assert
            Assert.True(result > 0);

            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Section>()), Times.Once);

            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenSectionTitleIsEmpty_ThrowsBadRequestException()
        {
            // Arrange
            var dto = new CreateSectionDto
            {
                Title = "",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "A new section",
                Roomid = 1
            };
            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(
                () => _sectionService.CreateAsync(dto)
            );

            //Verify

            _sectionRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Section>()), 
                Times.Never);

            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), 
                Times.Never);
        }


        [Fact]
        public async Task CreateAsync_WhenSectionTitleAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var dto = new CreateSectionDto
            {
                Title = "Existing Section",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "A new section",
                Roomid = 1
            };
            var existingSection = new Section { Id = 1, Title = "Existing Section" };
            _sectionRepositoryMock
                .Setup(repo => repo.GetByTitleAsync(dto.Title))
                .ReturnsAsync(existingSection);
            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => _sectionService.CreateAsync(dto)
            );
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.AddAsync(It.IsAny<Section>()),
                Times.Never);
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(),
                Times.Never);
        }

        //Update Async Tests

        [Fact]

        public async Task UpdateAsync_WhenSectionDOesNotExists_ThrowsNotFoundException()
        {
            // Arrange
            var dto = new UpdateSectionDto
            {
                Title = "Updated Section",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "An updated section",
                Roomid = 1
            };
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync((Section)null);
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _sectionService.UpdateAsync(1, dto)
            );
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Never);
        }


        [Fact]
        public async Task UpdateAsync_WhenSectionTitleIsEmpty_ThrowsBadRequestException()
        {
            // Arrange
            var dto = new UpdateSectionDto
            {
                Title = "",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "An updated section",
                Roomid = 1
            };
            var existingSection = new Section { Id = 1, Title = "Existing Section" };
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(existingSection);
            // Act & Assert
            await Assert.ThrowsAsync<BadRequestException>(
                () => _sectionService.UpdateAsync(1, dto)
            );
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_WhenSectionTitleAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            var dto = new UpdateSectionDto
            {
                Title = "Existing Section",
                Sectionnumber = 1,
                Capacity = 100,
                Sectionfloor = 2,
                Description = "An updated section",
                Roomid = 1
            };
            var existingSection = new Section { Id = 1, Title = "Existing Section" };
            var anotherSectionWithSameTitle = new Section { Id = 2, Title = "Existing Section" };
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(existingSection);
            _sectionRepositoryMock
                .Setup(repo => repo.GetByTitleAsync(dto.Title))
                .ReturnsAsync(anotherSectionWithSameTitle);
            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => _sectionService.UpdateAsync(1, dto)
            );
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Never);
        }

        // Delete Async Tests

        [Fact]
        public async Task DeleteAsync_WhenSectionExists_DeletesSection()
        {
            // Arrange
            var existingSection = new Section {
                Id = 1, 
                Title = "Existing Section" };

            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(existingSection);

            _sectionRepositoryMock
                .Setup(repo => repo.Delete(existingSection));
               
            _sectionRepositoryMock
                .Setup(repo => repo.SaveAsync())
                .Returns(Task.CompletedTask);
            // Act
            await _sectionService.DeleteAsync(1);
            // Assert
            _sectionRepositoryMock.Verify(
                repo => repo.Delete(existingSection), Times.Once);
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Once);
        }

        [Fact]

        public async Task DeleteAsync_WhenSectionDoesNotExist_ThrowsNotFoundException()
        {
            // Arrange
            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync((Section)null);
            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _sectionService.DeleteAsync(1)
            );
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WhenSectionIsNotEmpty_ThrowsConflictException()
        {
            // Arrange
            var sectionId = 1;
            var existingSection = new Section
            {
                Id = sectionId,
                Title = "Existing Section",
                BookCases = new List<BookCase>
                {
                    new BookCase { 
                        Id = 1, 
                        Casenumber = 1 }
                }
            };

            _sectionRepositoryMock
                .Setup(repo => repo.GetByIdAsync(sectionId))
                .ReturnsAsync(existingSection);

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(
                () => _sectionService.DeleteAsync(sectionId)
            );
            
            //Verify
            _sectionRepositoryMock.Verify(
                repo => repo.SaveAsync(), Times.Never);
        }
    }
}
