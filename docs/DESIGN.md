# Overview
The Home ERP is designed to manage family member, health, scheduling, billing, goals, events, finances, contacts, inventory, cooking, chores, and custom modules needed to handle family affairs and management.

# Architectural Design
Home ERP will have two version to support local and multi-user, multi-machine access. The local access version is in active development as a console application, but will support a graphical user interface for a single-machine application. The multi-user, multi-machine version will have a layered, modular design, to support multi-access, remote users.

## Core Framework

### Data Layer
1. SQL Database
Currently, the MUMM edition will incorporate a MariaDB/MySQL instance. The database schema design can be found in the "/designs" folder (currently unavailable).
2. The LE edition will incorporate an SQLite instance for storing simple data. The database schema design can be found in the "/designs" folder (currently unavailable).

### Business Layer

### User Layer

## MUMM Specific Design

The Home ERP core systems are as follows:

### Data Layer
1. SQL Database
Currently, the MUMM edition will incorporate a MariaDB/MySQL instance. The database schema can be found in the "/designs" folder (currently unavailable).
2. The LE edition will incorporate an SQLite instance for storing simple data. The database schema can be found in the "/designs" folder (currently unavailable).

### Business Layer

### User Layer

## LE Specific Design