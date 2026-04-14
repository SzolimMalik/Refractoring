using System;

public class RepoClass
{
    RepoInterface repo;
    public RepoClass(RepoInterface repository)
    {
        repo = repository;
    }
    public Object GetItem(string query)
    {
        return repo.GetItem(query);
    }
}