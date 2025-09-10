//*****************************************************************************
//** 1733. Minimum Number of People to Teach                        leetcode **
//*****************************************************************************
//** Friends can’t speak, their tongues divide,                              **
//** One new word could bridge the wide.                                     **
//** Teach the few, the rest will flow,                                      **
//** Unity blooms when voices grow.                                          **
//*****************************************************************************


int minimumTeachings(int n, int** languages, int languagesSize, int* languagesColSize, int** friendships, int friendshipsSize, int* friendshipsColSize) {
    int* cncon = (int*)calloc(languagesSize, sizeof(int));
    int cnconCount = 0;

    for (int i = 0; i < friendshipsSize; i++)
    {
        int u = friendships[i][0] - 1; 
        int v = friendships[i][1] - 1;

        bool conm = false;

        char seen[501] = {0};
        for (int j = 0; j < languagesColSize[u]; j++)
        {
            seen[languages[u][j]] = 1;
        }
        for (int j = 0; j < languagesColSize[v]; j++)
        {
            if (seen[languages[v][j]])
            {
                conm = true;
                break;
            }
        }

        if (!conm)
        {
            if (!cncon[u])
            {
                cncon[u] = 1;
                cnconCount++;
            }
            if (!cncon[v])
            {
                cncon[v] = 1;
                cnconCount++;
            }
        }
    }

    if (cnconCount == 0)
    {
        free(cncon);
        return 0;
    }

    int* cnt = (int*)calloc(n + 1, sizeof(int));
    int max_cnt = 0;

    for (int u = 0; u < languagesSize; u++)
    {
        if (cncon[u])
        {
            for (int j = 0; j < languagesColSize[u]; j++)
            {
                int lan = languages[u][j];
                cnt[lan]++;
                if (cnt[lan] > max_cnt)
                {
                    max_cnt = cnt[lan];
                }
            }
        }
    }

    free(cnt);
    free(cncon);

    return cnconCount - max_cnt;
}