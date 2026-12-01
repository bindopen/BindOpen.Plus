# Todo list for BindOpen

## Next tasks

### Bpm
- [ ] Extension store : adding packages
- [ ] Using Xml dictionaries for extensions
- [ ] Script: Handle properties (func1.func2)
- [ ] Script: Handle returned type
- [ ] Script: Handle repeated parameters
- [ ] Checking value of meta specs
- [ ] Handle IO for all the classes
- [ ] XSD location URI updated to docs.bindopen.org/xsd
- [ ] Implementing Hosting layer

### Databases / Forms
- [ ] Fix bug
- [ ] Add sqlValue script function
- [X] Fixing bug in database table building
- [ ] UseQuery si SelectTuple is null

## Stuff to check out later on

### Bpm

#### v.1.3
* Loading connectors, entities, functions, tasks

#### v.1.2
* Integrate .net core logging/config

#### v.1.1
* Instantiate host with AddBindOpen method
* See whether startup logger makes sense
* SetLogger must be guessed automatically
* ScriptingFactory -> BdoScript
* Simplify script interpretation
* Improve extension handling
* Make logging work again
* Add Getting Help + Contributors sections in README.md
* Handle expcetions correctly.
* Simplify extension item management
* Improve OptionsSet
* Implement a relevant readme file
* Add Expression data value type
* Optimize serialization
* Improve AppModule management (DbFluent mode)
* Make XSD files work
* ToApiDto: Use standard Result class
* SetConfiguration Extension

### Databases
* Review the CreateParameterWildString method
* See whether AsScript extension must return a ScriptWord or a BdoExpression
* Null exception in .BdoMetaSet.Repair: UsingParameters without parameters
* Add Getting Help + Contributors sections in README.md
* Api filter and sort clauses
* Apply data value type of the field from Field<T> methods
* BdoDb.FieldAsScript<DbImage>(expr1, expr2) expr2 = Fun<field>
* BdoDb.FieldAsLiteral versus FieldAsValue
* Update MSSqlServer database query builder
* Bug with JoinCondition<expr1, expr2>(name)
* Table<DbAddress>() -> In Update, fields does not repeat table if the same as the query
* FieldAsParameter<DbClient> in IdValue : if value is null, ISNULL(value)
* Implement Merge methods
* To be able to remove stored query. Remove all also.
* Converting table (derived, query, tuple) in script
* Converting tuple in script
* Make Where clause as a tree of function(string)/expression
* Make BdoDb easier.
	- Create interface IDbParameter that inherites IScalarELement.
	- Implement AsDbExp to handle.
	- BdoScript -> ScriptFactory

### Forms
* Review the CreateParameterWildString method
* See whether AsScript extension must return a ScriptWord or a DataExpression
* Null exception in .DataElementSet.Repair: UsingParameters without parameters
* Add Getting Help + Contributors sections in README.md
* Api filter and sort clauses
* Apply data value type of the field from Field<T> methods
* DataElementSet.FieldAsScript<DbImage>(expr1, expr2) expr2 = Fun<field>
* DataElementSet.FieldAsLiteral versus FieldAsValue
* Update MSSqlServer database query builder
* Bug with JoinCondition<expr1, expr2>(name)
* Table<DbAddress>() -> In Update, fields does not repeat table if the same as the query
* FieldAsParameter<DbClient> in IdValue : if value is null, ISNULL(value)
* Implement Merge methods
* To be able to remove stored query. Remove all also.
* Converting table (derived, query, tuple) in script
* Converting tuple in script
* Make Where clause as a tree of function(string)/expression
* Make DataElementSet easier.
	- Create interface IDbParameter that inherites IScalarELement.
	- Implement AsDbExp to handle.
	- DataElementSet -> ScriptFactory

## Bugs to fix later on

* Databases: Handle fields in select as script: BdoDb.FieldAsScript<DbImage>(p => p.Data, BdoDb.DecodeBase64(BdoDb.Field("Data")))
* Forms: Handle fields in select as script: DataElementSet.FieldAsScript<DbImage>(p => p.Data, DataElementSet.DecodeBase64(DataElementSet.Field("Data")))

