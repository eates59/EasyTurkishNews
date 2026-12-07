// This file documents how to create the initial EF Core migration
// Run from Package Manager Console in Visual Studio:
// Add-Migration InitialCreate
// Update-Database

// The migration will create:
// - Categories table with indexes on Slug
// - Articles table with indexes on Slug, IsPublished, and PublishedAt
// - Foreign key relationship from Articles to Categories
