output "frontend_url" {
	description = "Public URL of the frontend Web App"
	value       = "https://${azurerm_linux_web_app.frontend.default_hostname}"
}

output "backend_url" {
	description = "Public URL of the backend Web App"
	value       = "https://${azurerm_linux_web_app.backend.default_hostname}"
}

output "sql_server_fqdn" {
	description = "FQDN of the Azure SQL Server"
	value       = azurerm_mssql_server.main.fully_qualified_domain_name
}

output "sql_database_name" {
	description = "Azure SQL Database name"
	value       = azurerm_mssql_database.main.name
}
